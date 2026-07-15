using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class UserRepository(SzeitsDbContext context) : Repository<User>(context), IUserRepository
{
    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        Set.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<User?> GetByEmailWithRolesAsync(string email, CancellationToken cancellationToken = default) =>
        WithRolesQuery().FirstOrDefaultAsync(u => u.Email == email, cancellationToken);

    public Task<User?> GetByIdWithRolesAsync(long id, CancellationToken cancellationToken = default) =>
        WithRolesQuery().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public Task<List<User>> GetByRoleNamesAsync(IReadOnlyList<string> roleNames, CancellationToken cancellationToken = default) =>
        Set
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .Where(u => u.UserRoles.Any(ur => roleNames.Contains(ur.Role.Name)))
            .OrderBy(u => u.CreatedAt)
            .ToListAsync(cancellationToken);

    private IQueryable<User> WithRolesQuery() =>
        Set
            .Include(u => u.Candidate)
            .Include(u => u.Employee)
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.RolePermissions).ThenInclude(rp => rp.Permission);
}
