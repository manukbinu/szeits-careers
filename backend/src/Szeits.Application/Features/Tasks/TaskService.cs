using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.AuditLogs;
using Szeits.Application.Features.Notifications;
using Szeits.Application.Features.Tasks.DTOs;
using Szeits.Domain.Constants;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Tasks;

public class TaskService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    INotificationService notificationService,
    IAuditLogService auditLogService,
    TimeProvider timeProvider) : ITaskService
{
    public async Task<IReadOnlyList<TaskListItemDto>> GetBoardAsync(long? projectId, TaskItemStatus? status, long? assignedToEmployeeId, CancellationToken cancellationToken = default)
    {
        var tasks = await unitOfWork.Tasks.GetAllWithDetailsAsync(projectId, status, assignedToEmployeeId, cancellationToken);
        return tasks.Select(ToListItemDto).ToList();
    }

    public async Task<IReadOnlyList<TaskListItemDto>> GetMyBoardAsync(CancellationToken cancellationToken = default)
    {
        var employeeId = currentUserService.EmployeeId
            ?? throw new ForbiddenAccessException("This account has no employee profile.");
        var tasks = await unitOfWork.Tasks.GetForEmployeeAsync(employeeId, cancellationToken);
        return tasks.Select(ToListItemDto).ToList();
    }

    public async Task<TaskDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var task = await GetOrThrowAsync(id, cancellationToken);
        EnsureCanView(task);
        return ToDto(task);
    }

    public async Task<TaskDto> CreateAsync(CreateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var assignee = await unitOfWork.Employees.GetByIdAsync(request.AssignedToEmployeeId, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), request.AssignedToEmployeeId);

        if (request.ProjectId is not null && await unitOfWork.Projects.GetByIdAsync(request.ProjectId.Value, cancellationToken) is null)
            throw new NotFoundException(nameof(Project), request.ProjectId.Value);

        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            ExpectedOutput = request.ExpectedOutput,
            ProjectId = request.ProjectId,
            AssignedToEmployeeId = request.AssignedToEmployeeId,
            AssignedByUserId = currentUserService.UserId!.Value,
            Priority = request.Priority,
            StartDate = request.StartDate,
            DueDate = request.DueDate,
            EstimatedHours = request.EstimatedHours,
        };
        await unitOfWork.Tasks.AddAsync(task, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await notificationService.CreateAsync(
            assignee.UserId, NotificationType.NewTaskAssignment, "New task assigned",
            $"You've been assigned a new task: \"{task.Title}\".", $"/tasks/{task.Id}", cancellationToken);

        return await GetByIdAsync(task.Id, cancellationToken);
    }

    public async Task<TaskDto> UpdateAsync(long id, UpdateTaskRequest request, CancellationToken cancellationToken = default)
    {
        var task = await unitOfWork.Tasks.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        if (await unitOfWork.Employees.GetByIdAsync(request.AssignedToEmployeeId, cancellationToken) is null)
            throw new NotFoundException(nameof(Employee), request.AssignedToEmployeeId);

        if (request.ProjectId is not null && await unitOfWork.Projects.GetByIdAsync(request.ProjectId.Value, cancellationToken) is null)
            throw new NotFoundException(nameof(Project), request.ProjectId.Value);

        task.Title = request.Title;
        task.Description = request.Description;
        task.ExpectedOutput = request.ExpectedOutput;
        task.ProjectId = request.ProjectId;
        task.AssignedToEmployeeId = request.AssignedToEmployeeId;
        task.Priority = request.Priority;
        task.StartDate = request.StartDate;
        task.DueDate = request.DueDate;
        task.EstimatedHours = request.EstimatedHours;
        task.ActualHours = request.ActualHours;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<TaskDto> UpdateStatusAsync(long id, UpdateTaskStatusRequest request, CancellationToken cancellationToken = default)
    {
        var task = await GetOrThrowAsync(id, cancellationToken);
        EnsureCanUpdateStatus(task);

        if (!TaskStatusTransitions.Legal.TryGetValue(task.Status, out var legalNext) || !legalNext.Contains(request.NewStatus))
            throw new ConflictException($"Cannot move a task from '{task.Status}' to '{request.NewStatus}'.");

        var oldStatus = task.Status;
        task.Status = request.NewStatus;
        if (request.NewStatus == TaskItemStatus.Completed)
        {
            task.CompletedAt = timeProvider.GetUtcNow().UtcDateTime;
            task.ProgressPercentage = 100;
        }
        else if (task.CompletedAt is not null)
        {
            task.CompletedAt = null;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditLogService.LogAsync(AuditAction.Updated, nameof(TaskItem), id, oldStatus.ToString(), request.NewStatus.ToString(), cancellationToken);

        if (request.NewStatus == TaskItemStatus.Completed)
        {
            await notificationService.CreateAsync(
                task.AssignedByUserId, NotificationType.TaskCompletion, "Task completed",
                $"\"{task.Title}\" was marked as completed.", $"/tasks/{task.Id}", cancellationToken);
        }

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<TaskDto> UpdateProgressAsync(long id, UpdateTaskProgressRequest request, CancellationToken cancellationToken = default)
    {
        var task = await GetOrThrowAsync(id, cancellationToken);
        EnsureCanUpdateStatus(task);

        if (request.ProgressPercentage is < 0 or > 100)
            throw new ConflictException("Progress percentage must be between 0 and 100.");

        task.ProgressPercentage = request.ProgressPercentage;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<TaskCommentDto> AddCommentAsync(long id, CreateTaskCommentRequest request, CancellationToken cancellationToken = default)
    {
        var task = await unitOfWork.Tasks.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        if (currentUserService.EmployeeId != task.AssignedToEmployeeId)
            throw new ForbiddenAccessException("You can only comment on your own assigned tasks.");

        var comment = new TaskComment
        {
            TaskItemId = id,
            AuthorUserId = currentUserService.UserId!.Value,
            CommentText = request.CommentText,
        };
        await unitOfWork.TaskComments.AddAsync(comment, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var withDetails = await GetOrThrowAsync(id, cancellationToken);
        var added = withDetails.Comments.First(c => c.Id == comment.Id);
        return ToCommentDto(added);
    }

    public async Task<IReadOnlyList<TaskCommentDto>> GetCommentsAsync(long id, CancellationToken cancellationToken = default)
    {
        var task = await GetOrThrowAsync(id, cancellationToken);
        EnsureCanView(task);
        return task.Comments.OrderBy(c => c.CreatedAt).Select(ToCommentDto).ToList();
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var task = await unitOfWork.Tasks.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), id);

        unitOfWork.Tasks.Remove(task);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private void EnsureCanView(TaskItem task)
    {
        if (currentUserService.HasPermission(PermissionCodes.TasksViewAll)) return;
        if (currentUserService.HasPermission(PermissionCodes.TasksViewOwn) && currentUserService.EmployeeId == task.AssignedToEmployeeId) return;
        throw new ForbiddenAccessException("You do not have permission to view this task.");
    }

    private void EnsureCanUpdateStatus(TaskItem task)
    {
        if (currentUserService.HasPermission(PermissionCodes.TasksEdit)) return;
        if (currentUserService.HasPermission(PermissionCodes.TasksUpdateOwnStatus) && currentUserService.EmployeeId == task.AssignedToEmployeeId) return;
        throw new ForbiddenAccessException("You do not have permission to update this task.");
    }

    private async Task<TaskItem> GetOrThrowAsync(long id, CancellationToken cancellationToken) =>
        await unitOfWork.Tasks.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), id);

    private static TaskListItemDto ToListItemDto(TaskItem t) => new(
        t.Id, t.Title, t.ProjectId, t.Project?.Name,
        t.AssignedToEmployeeId, $"{t.AssignedToEmployee.User.FirstName} {t.AssignedToEmployee.User.LastName}",
        t.Priority, t.Status, t.ProgressPercentage, t.DueDate);

    private static TaskCommentDto ToCommentDto(TaskComment c) => new(
        c.Id, c.AuthorUserId, $"{c.AuthorUser.FirstName} {c.AuthorUser.LastName}", c.CommentText, c.CreatedAt);

    private static TaskDto ToDto(TaskItem t) => new(
        t.Id, t.Title, t.Description, t.ExpectedOutput, t.ProjectId, t.Project?.Name,
        t.AssignedToEmployeeId, $"{t.AssignedToEmployee.User.FirstName} {t.AssignedToEmployee.User.LastName}",
        t.AssignedByUserId, $"{t.AssignedByUser.FirstName} {t.AssignedByUser.LastName}",
        t.Priority, t.Status, t.ProgressPercentage, t.StartDate, t.DueDate, t.EstimatedHours, t.ActualHours, t.CompletedAt,
        t.Comments.OrderBy(c => c.CreatedAt).Select(ToCommentDto).ToList(),
        t.Deliverables.OrderByDescending(d => d.Version).Select(d => new TaskDeliverableDto(
            d.Id, d.SubmittedByEmployeeId, d.SubmittedByEmployee is null ? "" : $"{d.SubmittedByEmployee.User.FirstName} {d.SubmittedByEmployee.User.LastName}",
            d.FileName, d.ContentType, d.SizeBytes, d.Description, d.Version, d.Status,
            d.ReviewedByUserId, d.ReviewedByUser is null ? null : $"{d.ReviewedByUser.FirstName} {d.ReviewedByUser.LastName}", d.ReviewedAt, d.ReviewNotes, d.CreatedAt)).ToList());
}
