using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specialized repository (Tier 2) — department screens need ManagerEmployee.User
/// eager-loaded, which the generic IRepository&lt;T&gt; can't express from the Application layer.</summary>
public interface IDepartmentRepository : IRepository<Department>
{
    Task<Department?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default);

    Task<List<Department>> GetAllWithDetailsAsync(bool includeInactive, CancellationToken cancellationToken = default);
}
