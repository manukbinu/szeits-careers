using Szeits.Domain.Enums;

namespace Szeits.Domain.Constants;

/// <summary>Legal next-states for each TaskItemStatus, same Dictionary shape as
/// ApplicationStatusTransitions. Enforced by TaskService.UpdateStatusAsync — an attempted
/// transition not listed here throws ConflictException.</summary>
public static class TaskStatusTransitions
{
    public static readonly IReadOnlyDictionary<TaskItemStatus, TaskItemStatus[]> Legal = new Dictionary<TaskItemStatus, TaskItemStatus[]>
    {
        [TaskItemStatus.NotStarted] = [TaskItemStatus.InProgress],
        [TaskItemStatus.InProgress] = [TaskItemStatus.Blocked, TaskItemStatus.ReviewPending, TaskItemStatus.Completed],
        [TaskItemStatus.Blocked] = [TaskItemStatus.InProgress],
        [TaskItemStatus.ReviewPending] = [TaskItemStatus.Completed, TaskItemStatus.Reopened],
        [TaskItemStatus.Completed] = [TaskItemStatus.Reopened],
        [TaskItemStatus.Reopened] = [TaskItemStatus.InProgress],
    };
}
