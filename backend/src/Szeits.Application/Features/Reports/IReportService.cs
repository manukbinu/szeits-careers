using Szeits.Application.Features.Reports.DTOs;

namespace Szeits.Application.Features.Reports;

public interface IReportService
{
    Task<DashboardReportDto> GetDashboardReportAsync(CancellationToken cancellationToken = default);

    /// <summary>Caller must hold reports.viewAllPerformance (any employeeId) or
    /// reports.viewOwnPerformance (only their own employeeId) — enforced inside the service since
    /// it's an OR of two permissions with an ownership check, not expressible as a single policy.</summary>
    Task<EmployeePerformanceReportDto> GetEmployeePerformanceAsync(long employeeId, CancellationToken cancellationToken = default);

    Task<(byte[] Content, string FileName, string ContentType)> ExportAsync(
        ReportExportType type, ReportExportFormat format, long? employeeId, CancellationToken cancellationToken = default);
}
