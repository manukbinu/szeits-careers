using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Tasks.DTOs;

public record TaskDto(
    long Id,
    string Title,
    string Description,
    string? ExpectedOutput,
    long? ProjectId,
    string? ProjectName,
    long AssignedToEmployeeId,
    string AssignedToEmployeeName,
    long AssignedByUserId,
    string AssignedByUserName,
    TaskPriority Priority,
    TaskItemStatus Status,
    int ProgressPercentage,
    DateOnly? StartDate,
    DateOnly? DueDate,
    decimal? EstimatedHours,
    decimal? ActualHours,
    DateTime? CompletedAt,
    IReadOnlyList<TaskCommentDto> Comments,
    IReadOnlyList<TaskDeliverableDto> Deliverables);

public record TaskListItemDto(
    long Id,
    string Title,
    long? ProjectId,
    string? ProjectName,
    long AssignedToEmployeeId,
    string AssignedToEmployeeName,
    TaskPriority Priority,
    TaskItemStatus Status,
    int ProgressPercentage,
    DateOnly? DueDate);

public record CreateTaskRequest(
    string Title,
    string Description,
    string? ExpectedOutput,
    long? ProjectId,
    long AssignedToEmployeeId,
    TaskPriority Priority,
    DateOnly? StartDate,
    DateOnly? DueDate,
    decimal? EstimatedHours);

public record UpdateTaskRequest(
    string Title,
    string Description,
    string? ExpectedOutput,
    long? ProjectId,
    long AssignedToEmployeeId,
    TaskPriority Priority,
    DateOnly? StartDate,
    DateOnly? DueDate,
    decimal? EstimatedHours,
    decimal? ActualHours);

public record UpdateTaskStatusRequest(TaskItemStatus NewStatus);

public record UpdateTaskProgressRequest(int ProgressPercentage);

public record CreateTaskCommentRequest(string CommentText);

public record TaskCommentDto(long Id, long AuthorUserId, string AuthorUserName, string CommentText, DateTime CreatedAt);

public record TaskDeliverableDto(
    long Id,
    long SubmittedByEmployeeId,
    string SubmittedByEmployeeName,
    string FileName,
    string ContentType,
    long SizeBytes,
    string? Description,
    int Version,
    DeliverableStatus Status,
    long? ReviewedByUserId,
    string? ReviewedByUserName,
    DateTime? ReviewedAt,
    string? ReviewNotes,
    DateTime CreatedAt);
