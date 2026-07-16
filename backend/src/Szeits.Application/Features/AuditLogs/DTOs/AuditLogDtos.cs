namespace Szeits.Application.Features.AuditLogs.DTOs;

public record AuditLogDto(
    long Id,
    DateTime CreatedAt,
    string? ActorName,
    string? ActorEmail,
    string Action,
    string EntityName,
    long EntityId,
    string? OldValues,
    string? NewValues,
    string? IpAddress);
