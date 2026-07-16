using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class DepartmentRepository(SzeitsDbContext context) : Repository<Department>(context), IDepartmentRepository
{
    public Task<Department?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public Task<List<Department>> GetAllWithDetailsAsync(bool includeInactive, CancellationToken cancellationToken = default)
    {
        var query = WithDetailsQuery();
        if (!includeInactive) query = query.Where(d => d.IsActive);
        return query.OrderBy(d => d.Name).ToListAsync(cancellationToken);
    }

    private IQueryable<Department> WithDetailsQuery() =>
        Set.Include(d => d.ManagerEmployee).ThenInclude(m => m!.User);
}
