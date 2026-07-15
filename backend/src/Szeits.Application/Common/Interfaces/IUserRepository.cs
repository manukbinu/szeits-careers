using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specific query shapes needed across Auth (login/refresh/me/register) — kept off the
/// generic IRepository&lt;T&gt; so Application never needs EF Core's IQueryable async extensions
/// (Include/FirstOrDefaultAsync live in Microsoft.EntityFrameworkCore, which only Infrastructure
/// may reference). Each method's Infrastructure implementation eager-loads exactly what its
/// name promises.</summary>
public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);

    /// <summary>Includes Candidate, Employee, and UserRoles -> Role -> RolePermissions -> Permission —
    /// everything JwtTokenService needs to embed claims.</summary>
    Task<User?> GetByEmailWithRolesAsync(string email, CancellationToken cancellationToken = default);

    Task<User?> GetByIdWithRolesAsync(long id, CancellationToken cancellationToken = default);

    /// <summary>Users holding any of the given role names (e.g. HR/Admin for the staff account
    /// list) — includes UserRoles -> Role so callers can read back which role each user has.</summary>
    Task<List<User>> GetByRoleNamesAsync(IReadOnlyList<string> roleNames, CancellationToken cancellationToken = default);
}
