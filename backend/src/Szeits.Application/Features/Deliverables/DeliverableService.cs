using FluentValidation;
using FluentValidation.Results;
using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.AuditLogs;
using Szeits.Application.Features.Deliverables.DTOs;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Deliverables;

public class DeliverableService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    IFileStorageService fileStorageService,
    IAuditLogService auditLogService,
    TimeProvider timeProvider) : IDeliverableService
{
    private const long MaxDeliverableSizeBytes = 20 * 1024 * 1024;
    private const string DeliverableContainer = "deliverables";

    public async Task<DeliverableDto> SubmitAsync(long taskItemId, Stream fileContent, string fileName, string contentType, string? description, CancellationToken cancellationToken = default)
    {
        var task = await unitOfWork.Tasks.GetByIdAsync(taskItemId, cancellationToken)
            ?? throw new NotFoundException(nameof(TaskItem), taskItemId);

        if (currentUserService.EmployeeId != task.AssignedToEmployeeId)
            throw new ForbiddenAccessException("You can only submit deliverables for your own assigned tasks.");

        using var buffered = new MemoryStream();
        await fileContent.CopyToAsync(buffered, cancellationToken);
        if (buffered.Length > MaxDeliverableSizeBytes)
        {
            throw new ValidationException([
                new ValidationFailure(nameof(fileName), "Deliverable files must be 20 MB or smaller."),
            ]);
        }

        buffered.Position = 0;
        var storedPath = await fileStorageService.SaveAsync(buffered, fileName, DeliverableContainer, cancellationToken);

        var priorVersions = await unitOfWork.Deliverables.ListAsync(d => d.TaskItemId == taskItemId, cancellationToken: cancellationToken);
        var deliverable = new Deliverable
        {
            TaskItemId = taskItemId,
            SubmittedByEmployeeId = currentUserService.EmployeeId!.Value,
            FileUrl = storedPath,
            FileName = fileName,
            ContentType = contentType,
            SizeBytes = buffered.Length,
            Description = description,
            Version = priorVersions.Count + 1,
            Status = DeliverableStatus.Submitted,
        };
        await unitOfWork.Deliverables.AddAsync(deliverable, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetOrThrowDtoAsync(deliverable.Id, cancellationToken);
    }

    public async Task<DeliverableDto> ReviewAsync(long deliverableId, ReviewDeliverableRequest request, CancellationToken cancellationToken = default)
    {
        if (request.NewStatus is not (DeliverableStatus.Approved or DeliverableStatus.RevisionRequested))
            throw new ConflictException($"A deliverable can only be reviewed to '{DeliverableStatus.Approved}' or '{DeliverableStatus.RevisionRequested}'.");

        var deliverable = await unitOfWork.Deliverables.GetByIdAsync(deliverableId, cancellationToken)
            ?? throw new NotFoundException(nameof(Deliverable), deliverableId);

        var oldStatus = deliverable.Status;
        deliverable.Status = request.NewStatus;
        deliverable.ReviewedByUserId = currentUserService.UserId!.Value;
        deliverable.ReviewedAt = timeProvider.GetUtcNow().UtcDateTime;
        deliverable.ReviewNotes = request.ReviewNotes;

        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditLogService.LogAsync(AuditAction.Updated, nameof(Deliverable), deliverableId, oldStatus.ToString(), request.NewStatus.ToString(), cancellationToken);
        return await GetOrThrowDtoAsync(deliverableId, cancellationToken);
    }

    public async Task<IReadOnlyList<DeliverableDto>> GetForTaskAsync(long taskItemId, CancellationToken cancellationToken = default)
    {
        var deliverables = await unitOfWork.Deliverables.GetForTaskAsync(taskItemId, cancellationToken);
        return deliverables.Select(ToDto).ToList();
    }

    public async Task<(Stream Content, string FileName, string ContentType)> DownloadAsync(long deliverableId, CancellationToken cancellationToken = default)
    {
        var deliverable = await unitOfWork.Deliverables.GetByIdAsync(deliverableId, cancellationToken)
            ?? throw new NotFoundException(nameof(Deliverable), deliverableId);

        var stream = await fileStorageService.ReadAsync(deliverable.FileUrl, cancellationToken);
        return (stream, deliverable.FileName, deliverable.ContentType);
    }

    private async Task<DeliverableDto> GetOrThrowDtoAsync(long id, CancellationToken cancellationToken)
    {
        var deliverable = await unitOfWork.Deliverables.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Deliverable), id);
        return ToDto(deliverable);
    }

    private static DeliverableDto ToDto(Deliverable d) => new(
        d.Id, d.TaskItemId, d.SubmittedByEmployeeId, $"{d.SubmittedByEmployee.User.FirstName} {d.SubmittedByEmployee.User.LastName}",
        d.FileName, d.ContentType, d.SizeBytes, d.Description, d.Version, d.Status,
        d.ReviewedByUserId, d.ReviewedByUser is null ? null : $"{d.ReviewedByUser.FirstName} {d.ReviewedByUser.LastName}", d.ReviewedAt, d.ReviewNotes, d.CreatedAt);
}
