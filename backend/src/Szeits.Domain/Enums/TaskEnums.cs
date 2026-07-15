namespace Szeits.Domain.Enums;

/// <summary>Exact 6-value status list from the Employee Task Management spec.
/// Named TaskItemStatus (not TaskStatus) to avoid colliding with the implicitly-usable
/// System.Threading.Tasks.TaskStatus.</summary>
public enum TaskItemStatus
{
    NotStarted,
    InProgress,
    Blocked,
    ReviewPending,
    Completed,
    Reopened
}

public enum TaskPriority
{
    Low,
    Medium,
    High,
    Urgent
}

public enum DeliverableStatus
{
    Submitted,
    Approved,
    RevisionRequested
}

public enum ProjectStatus
{
    Planning,
    Active,
    OnHold,
    Completed,
    Cancelled
}
