using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

/// <summary>Drives the "Hiring Funnel" / "Applications Per Month" dashboard charts — a
/// generic AuditLog JSON diff is the wrong shape for that query pattern.</summary>
public class ApplicationStatusHistory : BaseEntity
{
    public long JobApplicationId { get; set; }
    public JobApplication JobApplication { get; set; } = null!;

    public ApplicationStatus? FromStatus { get; set; }
    public ApplicationStatus ToStatus { get; set; }

    public long ChangedByUserId { get; set; }
    public User ChangedByUser { get; set; } = null!;

    public DateTime ChangedAt { get; set; }
    public string? Notes { get; set; }
}
