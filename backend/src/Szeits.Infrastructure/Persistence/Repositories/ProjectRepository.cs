using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class ProjectRepository(SzeitsDbContext context) : Repository<Project>(context), IProjectRepository
{
    public Task<Project?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<List<Project>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default) =>
        WithDetailsQuery().OrderBy(p => p.Name).ToListAsync(cancellationToken);

    private IQueryable<Project> WithDetailsQuery() =>
        Set.Include(p => p.Department).Include(p => p.OwnerEmployee).ThenInclude(o => o!.User);
}
