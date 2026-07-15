using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

public class Notification : BaseEntity
{
    public long RecipientUserId { get; set; }
    public User RecipientUser { get; set; } = null!;

    public NotificationType Type { get; set; }
    public string Title { get; set; } = null!;
    public string Message { get; set; } = null!;
    public string? LinkUrl { get; set; }

    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }

    public NotificationChannel Channel { get; set; } = NotificationChannel.InApp;
    public DateTime? EmailSentAt { get; set; }
}
