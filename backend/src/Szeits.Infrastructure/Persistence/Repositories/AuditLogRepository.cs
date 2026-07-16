using Microsoft.EntityFrameworkCore;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class AuditLogRepository(SzeitsDbContext context) : Repository<AuditLog>(context), IAuditLogRepository
{
    public async Task<PagedResult<AuditLog>> SearchPagedAsync(AuditLogSearchFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = Set.Include(a => a.User).AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.EntityName)) query = query.Where(a => a.EntityName == filter.EntityName);
        if (filter.Action is not null) query = query.Where(a => a.Action == filter.Action);

        var orderedQuery = query.OrderByDescending(a => a.CreatedAt);
        var totalCount = await orderedQuery.CountAsync(cancellationToken);
        var items = await orderedQuery.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

        return new PagedResult<AuditLog> { Items = items, PageNumber = pageNumber, PageSize = pageSize, TotalCount = totalCount };
    }
}
