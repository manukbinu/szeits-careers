using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Dashboard.DTOs;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Dashboard;

public class DashboardService(IUnitOfWork unitOfWork, ICurrentUserService currentUserService, TimeProvider timeProvider) : IDashboardService
{
    public async Task<EmployeeDashboardStatsDto> GetMyStatsAsync(CancellationToken cancellationToken = default)
    {
        var employeeId = currentUserService.EmployeeId
            ?? throw new ForbiddenAccessException("This account has no employee profile.");

        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);
        var tasks = await unitOfWork.Tasks.ListAsync(t => t.AssignedToEmployeeId == employeeId, cancellationToken: cancellationToken);

        var completedCount = tasks.Count(t => t.Status == TaskItemStatus.Completed);
        var activeCount = tasks.Count(t => t.Status != TaskItemStatus.Completed);
        var overdueCount = tasks.Count(t => t.Status != TaskItemStatus.Completed && t.DueDate is not null && t.DueDate < today);
        var upcomingDeadlines = tasks.Count(t => t.Status != TaskItemStatus.Completed && t.DueDate is not null && t.DueDate >= today && t.DueDate <= today.AddDays(7));

        var denominator = Math.Max(1, completedCount + activeCount + overdueCount);
        var productivityScore = (int)Math.Round(100.0 * completedCount / denominator);

        return new EmployeeDashboardStatsDto(activeCount, completedCount, upcomingDeadlines, productivityScore);
    }

    public async Task<StaffDashboardStatsDto> GetStaffStatsAsync(CancellationToken cancellationToken = default)
    {
        var tasks = await unitOfWork.Tasks.ListAsync(cancellationToken: cancellationToken);
        var completedCount = tasks.Count(t => t.Status == TaskItemStatus.Completed);
        var activeCount = tasks.Count(t => t.Status != TaskItemStatus.Completed);

        return new StaffDashboardStatsDto(activeCount, completedCount);
    }
}
