using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specialized repository (Tier 2) — the employee list/interviewer-picker screen needs
/// User + Department + Manager.User eager-loaded, which the generic IRepository&lt;T&gt; can't
/// express from the Application layer.</summary>
public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default);

    Task<List<Employee>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
}
