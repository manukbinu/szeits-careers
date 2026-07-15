using Szeits.Domain.Common;
using Szeits.Domain.Enums;

namespace Szeits.Domain.Entities;

/// <summary>Maps to the spec's "Tasks" table (configured via ToTable("Tasks")). Named TaskItem
/// (not Task) to avoid colliding with the implicitly-usable System.Threading.Tasks.Task.</summary>
public class TaskItem : BaseEntity
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string? ExpectedOutput { get; set; }

    public long? ProjectId { get; set; }
    public Project? Project { get; set; }

    public long AssignedToEmployeeId { get; set; }
    public Employee AssignedToEmployee { get; set; } = null!;

    public long AssignedByUserId { get; set; }
    public User AssignedByUser { get; set; } = null!;

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskItemStatus Status { get; set; } = TaskItemStatus.NotStarted;

    /// <summary>Explicit spec field ("Update progress percentage") — more granular than Status alone.</summary>
    public int ProgressPercentage { get; set; }

    public DateOnly? StartDate { get; set; }
    public DateOnly? DueDate { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal? ActualHours { get; set; }

    /// <summary>Initial assignment-time attachment (e.g. a spec doc) — distinct from ad-hoc
    /// TaskComment attachments and from the employee's submitted Deliverables.</summary>
    public string? AttachmentFileUrl { get; set; }
    public string? AttachmentFileName { get; set; }

    public DateTime? CompletedAt { get; set; }

    public ICollection<TaskComment> Comments { get; set; } = new List<TaskComment>();
    public ICollection<Deliverable> Deliverables { get; set; } = new List<Deliverable>();
}
