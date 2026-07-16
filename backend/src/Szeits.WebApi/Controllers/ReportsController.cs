using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Szeits.Application.Features.Reports;
using Szeits.Application.Features.Reports.DTOs;
using Szeits.Domain.Constants;

namespace Szeits.WebApi.Controllers;

[ApiController]
[Route("api/v1/reports")]
[Authorize]
public class ReportsController(IReportService reportService) : ControllerBase
{
    [HttpGet("dashboard")]
    [Authorize(Policy = PermissionCodes.ReportsViewDashboard)]
    public async Task<ActionResult<DashboardReportDto>> GetDashboard(CancellationToken cancellationToken)
    {
        var report = await reportService.GetDashboardReportAsync(cancellationToken);
        return Ok(report);
    }

    [HttpGet("employee-performance/{employeeId:long}")]
    public async Task<ActionResult<EmployeePerformanceReportDto>> GetEmployeePerformance(long employeeId, CancellationToken cancellationToken)
    {
        var report = await reportService.GetEmployeePerformanceAsync(employeeId, cancellationToken);
        return Ok(report);
    }

    [HttpGet("export")]
    [Authorize(Policy = PermissionCodes.ReportsExport)]
    public async Task<IActionResult> Export(
        [FromQuery] ReportExportType type,
        [FromQuery] ReportExportFormat format,
        [FromQuery] long? employeeId,
        CancellationToken cancellationToken)
    {
        var (content, fileName, contentType) = await reportService.ExportAsync(type, format, employeeId, cancellationToken);
        return File(content, contentType, fileName);
    }
}
