using Szeits.Application.Common.Models;
using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specialized repository (Tier 2) — candidate profile screens need deep .Include()
/// (all six child collections + lookup names) plus filtered/paginated search that the generic
/// IRepository&lt;T&gt; can't express from the Application layer.</summary>
public interface ICandidateRepository : IRepository<Candidate>
{
    Task<Candidate?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default);

    Task<PagedResult<Candidate>> SearchPagedAsync(CandidateSearchFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
