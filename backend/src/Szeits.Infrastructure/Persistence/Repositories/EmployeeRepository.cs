using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class EmployeeRepository(SzeitsDbContext context) : Repository<Employee>(context), IEmployeeRepository
{
    public Task<Employee?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public Task<List<Employee>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default) =>
        WithDetailsQuery().OrderBy(e => e.User.FirstName).ThenBy(e => e.User.LastName).ToListAsync(cancellationToken);

    private IQueryable<Employee> WithDetailsQuery() =>
        Set
            .Include(e => e.User)
            .Include(e => e.Department)
            .Include(e => e.Country)
            .Include(e => e.Manager).ThenInclude(m => m!.User);
}
