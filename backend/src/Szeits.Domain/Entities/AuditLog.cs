using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

public class AuditLog : BaseEntity
{
    public long? UserId { get; set; }
    public User? User { get; set; }

    public string EntityName { get; set; } = null!;
    public long EntityId { get; set; }
    public AuditAction Action { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
}
