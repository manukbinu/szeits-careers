using Szeits.Application.Common.Models;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Common.Interfaces;

/// <summary>Specialized repository (Tier 2) — application screens need .Include()-based eager
/// loading (Vacancy, Candidate->User, StatusHistory->ChangedByUser) plus paginated/filtered
/// staff pipeline results the generic IRepository&lt;T&gt; can't express from Application.</summary>
public interface IJobApplicationRepository : IRepository<JobApplication>
{
    Task<JobApplication?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default);

    Task<List<JobApplication>> GetForCandidateAsync(long candidateId, CancellationToken cancellationToken = default);

    Task<PagedResult<JobApplication>> GetPagedForStaffAsync(long? vacancyId, ApplicationStatus? status, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
