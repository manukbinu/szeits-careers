using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class VacancyRepository(SzeitsDbContext context) : Repository<Vacancy>(context), IVacancyRepository
{
    public async Task<PagedResult<Vacancy>> GetPagedAsync(VacancyFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = WithDetailsQuery();

        if (filter.DepartmentId is not null) query = query.Where(v => v.DepartmentId == filter.DepartmentId);
        if (filter.Status is not null) query = query.Where(v => v.Status == filter.Status);
        if (!string.IsNullOrWhiteSpace(filter.SearchText)) query = query.Where(v => v.Title.Contains(filter.SearchText));

        return await PageAsync(query.OrderByDescending(v => v.CreatedAt), pageNumber, pageSize, cancellationToken);
    }

    public Task<Vacancy?> GetByIdWithDetailsAsync(long id, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

    public async Task<PagedResult<Vacancy>> GetPublishedPagedAsync(PublicVacancyFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = WithDetailsQuery().Where(v => v.Status == VacancyStatus.Published);

        if (filter.DepartmentId is not null) query = query.Where(v => v.DepartmentId == filter.DepartmentId);
        if (filter.EmploymentType is not null) query = query.Where(v => v.EmploymentType == filter.EmploymentType);
        if (filter.WorkMode is not null) query = query.Where(v => v.WorkMode == filter.WorkMode);
        if (!string.IsNullOrWhiteSpace(filter.LocationText)) query = query.Where(v => v.Location != null && v.Location.Contains(filter.LocationText));

        return await PageAsync(query.OrderByDescending(v => v.PostedAt), pageNumber, pageSize, cancellationToken);
    }

    public Task<Vacancy?> GetPublishedBySlugWithDetailsAsync(string slug, CancellationToken cancellationToken = default) =>
        WithDetailsQuery().FirstOrDefaultAsync(v => v.Slug == slug && v.Status == VacancyStatus.Published, cancellationToken);

    private IQueryable<Vacancy> WithDetailsQuery() =>
        Set
            .Include(v => v.Department)
            .Include(v => v.Country)
            .Include(v => v.RequiredSkills).ThenInclude(rs => rs.Skill)
            .Include(v => v.Applications);

    private static async Task<PagedResult<Vacancy>> PageAsync(IQueryable<Vacancy> orderedQuery, int pageNumber, int pageSize, CancellationToken cancellationToken)
    {
        var totalCount = await orderedQuery.CountAsync(cancellationToken);
        var items = await orderedQuery.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return new PagedResult<Vacancy> { Items = items, PageNumber = pageNumber, PageSize = pageSize, TotalCount = totalCount };
    }
}
