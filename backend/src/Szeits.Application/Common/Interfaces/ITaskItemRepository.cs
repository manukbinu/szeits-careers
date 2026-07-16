using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specialized repository (Tier 2) — task board/detail screens need
/// AssignedToEmployee.User, AssignedByUser, Project, Comments.AuthorUser, and Deliverables
/// eager-loaded, which the generic IRepository&lt;T&gt; can't express from the Application layer.</summary>
public interface ITaskItemRepository : IRepository<TaskItem>
{
    Task<TaskItem?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default);

    Task<List<TaskItem>> GetForEmployeeAsync(long employeeId, CancellationToken cancellationToken = default);

    Task<List<TaskItem>> GetAllWithDetailsAsync(long? projectId, TaskItemStatus? status, long? assignedToEmployeeId, CancellationToken cancellationToken = default);
}
