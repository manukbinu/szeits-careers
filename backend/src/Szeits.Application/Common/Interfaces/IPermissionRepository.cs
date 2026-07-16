using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specialized repository (Tier 2) — the roles/permissions viewer needs
/// RolePermissions.Role eager-loaded per permission, which the generic IRepository&lt;T&gt;
/// can't express from the Application layer.</summary>
public interface IPermissionRepository : IRepository<Permission>
{
    Task<List<Permission>> GetAllWithRolesAsync(CancellationToken cancellationToken = default);
}
