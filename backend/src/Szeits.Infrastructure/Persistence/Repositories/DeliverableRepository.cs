using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class DeliverableRepository(SzeitsDbContext context) : Repository<Deliverable>(context), IDeliverableRepository
{
    public Task<Deliverable?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public Task<List<Deliverable>> GetForTaskAsync(long taskItemId, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().Where(d => d.TaskItemId == taskItemId).OrderByDescending(d => d.Version).ToListAsync(cancellationToken);

    private IQueryable<Deliverable> WithDetailsQuery() =>
        Set.Include(d => d.SubmittedByEmployee).ThenInclude(e => e.User).Include(d => d.ReviewedByUser);
}
