namespace Szeits.Application.Features.Dashboard.DTOs;

public record EmployeeDashboardStatsDto(int ActiveTasks, int CompletedTasks, int UpcomingDeadlines, int ProductivityScore);

public record StaffDashboardStatsDto(int ActiveTasks, int CompletedTasks);
