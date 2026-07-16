using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Common.Models;
using Szeits.Application.Features.AuditLogs;
using Szeits.Application.Features.AuditLogs.DTOs;
using Szeits.Domain.Constants;
using Szeits.Domain.Enums;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1/audit-logs")]
[Authorize(Policy = PermissionCodes.AuditLogsView)]
public class AuditLogsController(IAuditLogService auditLogService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<AuditLogDto>>> Get(
        [FromQuery] string? entityName,
        [FromQuery] AuditAction? action,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var result = await auditLogService.SearchAsync(new AuditLogSearchFilter(entityName, action), pageNumber, pageSize, cancellationToken);
        return Ok(result);
    }
}
