using Szeits.Application.Common.Models;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Common.Interfaces;

public record AuditLogSearchFilter(string? EntityName, AuditAction? Action);

/// <summary>Specialized repository (Tier 2) — the audit log viewer needs AuditLog.User
/// eager-loaded (actor display name) plus paging, which the generic IRepository&lt;T&gt; can't
/// express from the Application layer. Mirrors ICandidateRepository.SearchPagedAsync.</summary>
public interface IAuditLogRepository : IRepository<AuditLog>
{
    Task<PagedResult<AuditLog>> SearchPagedAsync(AuditLogSearchFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
