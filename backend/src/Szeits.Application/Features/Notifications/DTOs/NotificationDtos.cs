using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Notifications.DTOs;

public record NotificationDto(
    long Id,
    NotificationType Type,
    string Title,
    string Message,
    string? LinkUrl,
    bool IsRead,
    DateTime CreatedAt);
