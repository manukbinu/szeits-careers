using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Features.Dashboard;
using Szeits.Application.Features.Dashboard.DTOs;
using Szeits.Domain.Constants;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1/dashboard")]
[Authorize]
public class DashboardController(IDashboardService dashboardService) : ControllerBase
{
    [HttpGet("me")]
    [Authorize(Policy = PermissionCodes.TasksViewOwn)]
    public async Task<ActionResult<EmployeeDashboardStatsDto>> GetMyStats(CancellationToken cancellationToken)
    {
        var stats = await dashboardService.GetMyStatsAsync(cancellationToken);
        return Ok(stats);
    }

    [HttpGet("staff")]
    [Authorize(Policy = PermissionCodes.TasksViewAll)]
    public async Task<ActionResult<StaffDashboardStatsDto>> GetStaffStats(CancellationToken cancellationToken)
    {
        var stats = await dashboardService.GetStaffStatsAsync(cancellationToken);
        return Ok(stats);
    }
}
