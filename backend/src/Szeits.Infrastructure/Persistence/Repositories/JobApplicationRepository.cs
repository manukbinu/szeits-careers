using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class JobApplicationRepository(SzeitsDbContext context) : Repository<JobApplication>(context), IJobApplicationRepository
{
    public Task<JobApplication?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public Task<List<JobApplication>> GetForCandidateAsync(long candidateId, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().Where(a => a.CandidateId == candidateId).OrderByDescending(a => a.AppliedAt).ToListAsync(cancellationToken);

    public async Task<PagedResult<JobApplication>> GetPagedForStaffAsync(long? vacancyId, ApplicationStatus? status, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = WithDetailsQuery();
        if (vacancyId is not null) query = query.Where(a => a.VacancyId == vacancyId);
        if (status is not null) query = query.Where(a => a.Status == status);

        var orderedQuery = query.OrderByDescending(a => a.AppliedAt);
        var totalCount = await orderedQuery.CountAsync(cancellationToken);
        var items = await orderedQuery.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return new PagedResult<JobApplication> { Items = items, PageNumber = pageNumber, PageSize = pageSize, TotalCount = totalCount };
    }

    private IQueryable<JobApplication> WithDetailsQuery() =>
        Set
            .Include(a => a.Vacancy)
            .Include(a => a.Candidate).ThenInclude(c => c.User)
            .Include(a => a.StatusHistory).ThenInclude(h => h.ChangedByUser);
}
