using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specialized repository (Tier 2) — deliverable lists need SubmittedByEmployee.User
/// and ReviewedByUser eager-loaded, which the generic IRepository&lt;T&gt; can't express from the
/// Application layer.</summary>
public interface IDeliverableRepository : IRepository<Deliverable>
{
    Task<Deliverable?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default);

    Task<List<Deliverable>> GetForTaskAsync(long taskItemId, CancellationToken cancellationToken = default);
}
