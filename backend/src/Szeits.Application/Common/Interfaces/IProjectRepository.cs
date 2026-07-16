using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specialized repository (Tier 2) — project screens need Department and
/// OwnerEmployee.User eager-loaded, which the generic IRepository&lt;T&gt; can't express from
/// the Application layer.</summary>
public interface IProjectRepository : IRepository<Project>
{
    Task<Project?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default);

    Task<List<Project>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
}
