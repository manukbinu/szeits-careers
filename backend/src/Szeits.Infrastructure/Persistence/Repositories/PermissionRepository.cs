using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class PermissionRepository(SzeitsDbContext context) : Repository<Permission>(context), IPermissionRepository
{
    public Task<List<Permission>> GetAllWithRolesAsync(CancellationToken cancellationToken = default) =>
        Set
            .Include(p => p.RolePermissions).ThenInclude(rp => rp.Role)
            .OrderBy(p => p.Module).ThenBy(p => p.Code)
            .ToListAsync(cancellationToken);
}
