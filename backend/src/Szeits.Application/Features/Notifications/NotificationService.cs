using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Notifications.DTOs;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Notifications;

public class NotificationService(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, TimeProvider timeProvider) : INotificationService
{
    public async Task CreateAsync(long recipientUserId, NotificationType type, string title, string message, string? linkUrl, CancellationToken cancellationToken = default)
    {
        await unitOfWork.Notifications.AddAsync(new Notification
        {
            RecipientUserId = recipientUserId,
            Type = type,
            Title = title,
            Message = message,
            LinkUrl = linkUrl,
            IsRead = false,
            Channel = NotificationChannel.InApp,
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<NotificationDto>> GetMineAsync(CancellationToken cancellationToken = default)
    {
        var userId = RequireUserId();
        var notifications = await unitOfWork.Notifications.ListAsync(n => n.RecipientUserId == userId, 50, cancellationToken);
        return notifications.OrderByDescending(n => n.CreatedAt).Select(ToDto).ToList();
    }

    public async Task<int> GetUnreadCountAsync(CancellationToken cancellationToken = default)
    {
        var userId = RequireUserId();
        var unread = await unitOfWork.Notifications.ListAsync(n => n.RecipientUserId == userId && !n.IsRead, cancellationToken: cancellationToken);
        return unread.Count;
    }

    public async Task MarkAsReadAsync(long id, CancellationToken cancellationToken = default)
    {
        var userId = RequireUserId();
        var notification = await unitOfWork.Notifications.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Notification), id);

        if (notification.RecipientUserId != userId)
            throw new ForbiddenAccessException("You can only mark your own notifications as read.");

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAt = timeProvider.GetUtcNow().UtcDateTime;
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task MarkAllAsReadAsync(CancellationToken cancellationToken = default)
    {
        var userId = RequireUserId();
        var unread = await unitOfWork.Notifications.ListAsync(n => n.RecipientUserId == userId && !n.IsRead, cancellationToken: cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;
        foreach (var notification in unread)
        {
            notification.IsRead = true;
            notification.ReadAt = now;
        }
        if (unread.Count > 0) await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private long RequireUserId() =>
        currentUserService.UserId ?? throw new ForbiddenAccessException("Not authenticated.");

    private static NotificationDto ToDto(Notification n) =>
        new(n.Id, n.Type, n.Title, n.Message, n.LinkUrl, n.IsRead, n.CreatedAt);
}
