using Szeits.Application.Common.Models;
using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specialized repository (Tier 2, see IUserRepository's doc-comment) — Vacancy screens
/// need .Include()-based eager loading (Department, RequiredSkills->Skill, Applications for the
/// count) plus paginated/filtered results, which the generic IRepository&lt;T&gt; can't express
/// from the Application layer.</summary>
public interface IVacancyRepository : IRepository<Vacancy>
{
    Task<PagedResult<Vacancy>> GetPagedAsync(VacancyFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Vacancy?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default);

    Task<PagedResult<Vacancy>> GetPublishedPagedAsync(PublicVacancyFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default);

    Task<Vacancy?> GetPublishedBySlugWithDetailsAsync(string slug, CancellationToken cancellationToken = default);
}
