using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class CandidateRepository(SzeitsDbContext context) : Repository<Candidate>(context), ICandidateRepository
{
    public Task<Candidate?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<PagedResult<Candidate>> SearchPagedAsync(CandidateSearchFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = WithDetailsQuery();

        if (filter.CountryId is not null) query = query.Where(c => c.CountryId == filter.CountryId);
        if (filter.SkillIds is { Count: > 0 }) query = query.Where(c => c.CandidateSkills.Any(cs => filter.SkillIds.Contains(cs.SkillId)));
        if (filter.MinYearsExperience is not null) query = query.Where(c => c.YearsOfExperience >= filter.MinYearsExperience);
        if (filter.MaxYearsExperience is not null) query = query.Where(c => c.YearsOfExperience <= filter.MaxYearsExperience);
        if (filter.MaxNoticePeriodDays is not null) query = query.Where(c => c.NoticePeriodDays <= filter.MaxNoticePeriodDays);
        if (!string.IsNullOrWhiteSpace(filter.LocationText))
            query = query.Where(c => (c.City != null && c.City.Contains(filter.LocationText)) || (c.PreferredLocation != null && c.PreferredLocation.Contains(filter.LocationText)));
        if (!string.IsNullOrWhiteSpace(filter.EducationText))
            query = query.Where(c => c.Education.Any(e =>
                e.Degree.Contains(filter.EducationText) || e.FieldOfStudy.Contains(filter.EducationText) || e.InstitutionName.Contains(filter.EducationText)));
        if (!string.IsNullOrWhiteSpace(filter.SearchText))
            query = query.Where(c => c.User.FirstName.Contains(filter.SearchText) || c.User.LastName.Contains(filter.SearchText) || c.User.Email.Contains(filter.SearchText));

        var orderedQuery = query.OrderByDescending(c => c.CreatedAt);
        var totalCount = await orderedQuery.CountAsync(cancellationToken);
        var items = await orderedQuery.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return new PagedResult<Candidate> { Items = items, PageNumber = pageNumber, PageSize = pageSize, TotalCount = totalCount };
    }

    private IQueryable<Candidate> WithDetailsQuery() =>
        Set
            .Include(c => c.User)
            .Include(c => c.Country)
            .Include(c => c.NationalityCountry)
            .Include(c => c.TimeZone)
            .Include(c => c.CandidateSkills).ThenInclude(cs => cs.Skill)
            .Include(c => c.Education)
            .Include(c => c.Experience)
            .Include(c => c.Certifications)
            .Include(c => c.Languages)
            .Include(c => c.Projects);
}
