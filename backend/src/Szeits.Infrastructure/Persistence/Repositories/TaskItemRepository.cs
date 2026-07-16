using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class TaskItemRepository(SzeitsDbContext context) : Repository<TaskItem>(context), ITaskItemRepository
{
    public Task<TaskItem?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<List<TaskItem>> GetForEmployeeAsync(long employeeId, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().Where(t => t.AssignedToEmployeeId == employeeId).OrderByDescending(t => t.CreatedAt).ToListAsync(cancellationToken);

    public Task<List<TaskItem>> GetAllWithDetailsAsync(long? projectId, TaskItemStatus? status, long? assignedToEmployeeId, CancellationToken cancellationToken = default)
    {
        var query = WithDetailsQuery();
        if (projectId is not null) query = query.Where(t => t.ProjectId == projectId);
        if (status is not null) query = query.Where(t => t.Status == status);
        if (assignedToEmployeeId is not null) query = query.Where(t => t.AssignedToEmployeeId == assignedToEmployeeId);

        return query.OrderByDescending(t => t.CreatedAt).ToListAsync(cancellationToken);
    }

    private IQueryable<TaskItem> WithDetailsQuery() =>
        Set
            .Include(t => t.AssignedToEmployee).ThenInclude(e => e.User)
            .Include(t => t.AssignedByUser)
            .Include(t => t.Project)
            .Include(t => t.Comments).ThenInclude(c => c.AuthorUser)
            .Include(t => t.Deliverables).ThenInclude(d => d.SubmittedByEmployee).ThenInclude(e => e.User)
            .Include(t => t.Deliverables).ThenInclude(d => d.ReviewedByUser);
}
