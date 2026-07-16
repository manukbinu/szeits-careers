using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Deliverables.DTOs;

public record DeliverableDto(
    long Id,
    long TaskItemId,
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

public record ReviewDeliverableRequest(DeliverableStatus NewStatus, string? ReviewNotes);
