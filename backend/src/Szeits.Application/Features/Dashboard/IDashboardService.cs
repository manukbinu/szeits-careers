using Szeits.Application.Features.Dashboard.DTOs;

namespace Szeits.Application.Features.Dashboard;

public interface IDashboardService
{
    Task<EmployeeDashboardStatsDto> GetMyStatsAsync(CancellationToken cancellationToken = default);

    Task<StaffDashboardStatsDto> GetStaffStatsAsync(CancellationToken cancellationToken = default);
}
