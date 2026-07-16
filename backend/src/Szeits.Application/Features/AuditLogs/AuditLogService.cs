using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;
using Szeits.Application.Features.AuditLogs.DTOs;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.AuditLogs;

public class AuditLogService(IUnitOfWork unitOfWork, ICurrentUserService currentUserService) : IAuditLogService
{
    public async Task LogAsync(AuditAction action, string entityName, long entityId, string? oldValues, string? newValues, CancellationToken cancellationToken = default)
    {
        await unitOfWork.AuditLogs.AddAsync(new AuditLog
        {
            UserId = currentUserService.UserId,
            EntityName = entityName,
            EntityId = entityId,
            Action = action,
            OldValues = oldValues,
            NewValues = newValues,
            IpAddress = currentUserService.IpAddress,
            UserAgent = currentUserService.UserAgent,
        }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedResult<AuditLogDto>> SearchAsync(AuditLogSearchFilter filter, int pageNumber, int pageSize, CancellationToken cancellationToken = default)
    {
        var result = await unitOfWork.AuditLogs.SearchPagedAsync(filter, pageNumber, pageSize, cancellationToken);
        return new PagedResult<AuditLogDto>
        {
            Items = result.Items.Select(ToDto).ToList(),
            PageNumber = result.PageNumber,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount,
        };
    }

    private static AuditLogDto ToDto(AuditLog log) => new(
        log.Id, log.CreatedAt, log.User is null ? null : $"{log.User.FirstName} {log.User.LastName}", log.User?.Email,
        log.Action.ToString(), log.EntityName, log.EntityId, log.OldValues, log.NewValues, log.IpAddress);
}
