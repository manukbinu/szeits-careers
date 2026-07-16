using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;
using Szeits.Application.Features.AuditLogs.DTOs;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.AuditLogs;

public interface IAuditLogService
{
    /// <summary>Fire-and-forget-style explicit call, mirroring INotificationService.CreateAsync —
    /// called by a feature service after its own SaveChangesAsync, as a separate save rather than
    /// a shared transaction. Actor/IP/UserAgent are read internally from ICurrentUserService, so
    /// callers only need to describe what happened.</summary>
    Task LogAsync(AuditAction action, string entityName, long entityId, string? oldValues, string? newValues, CancellationToken cancellationToken = default);

    Task<PagedResult<AuditLogDto>> SearchAsync(AuditLogSearchFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
}
