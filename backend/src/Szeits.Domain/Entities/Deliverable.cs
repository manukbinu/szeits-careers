using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

public class Deliverable : BaseEntity
{
    public long TaskItemId { get; set; }
    public TaskItem TaskItem { get; set; } = null!;

    public long SubmittedByEmployeeId { get; set; }
    public Employee SubmittedByEmployee { get; set; } = null!;

    public string FileUrl { get; set; } = null!;
    public string FileName { get; set; } = null!;
    public string ContentType { get; set; } = null!;
    public long SizeBytes { get; set; }
    public string? Description { get; set; }
    public int Version { get; set; } = 1;

    public DeliverableStatus Status { get; set; } = DeliverableStatus.Submitted;

    public long? ReviewedByUserId { get; set; }
    public User? ReviewedByUser { get; set; }
    public DateTime? ReviewedAt { get; set; }
    public string? ReviewNotes { get; set; }
}
