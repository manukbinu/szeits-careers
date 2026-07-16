using Szeits.Application.Features.Notifications.DTOs;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Notifications;

public interface INotificationService
{
    /// <summary>Fire-and-forget in-app notification creation, called by other feature services
    /// (application/interview status changes) — not exposed on any controller.</summary>
    Task CreateAsync(long recipientUserId, NotificationType type, string title, string message, string? linkUrl, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<NotificationDto>> GetMineAsync(CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default);

    Task MarkAsReadAsync(long id, CancellationToken cancellationToken = default);

    Task MarkAllAsReadAsync(CancellationToken cancellationToken = default);
}
