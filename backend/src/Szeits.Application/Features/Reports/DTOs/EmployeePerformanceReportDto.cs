namespace Szeits.Application.Features.Reports.DTOs;

/// <summary>ProductivityScore intentionally reuses the exact formula from
/// DashboardService.GetMyStatsAsync (completion-rate % with overdue tasks double-weighted in the
/// denominator) rather than the richer 3-factor formula sketched in the original phase plan —
/// that formula was flagged as needing stakeholder sign-off it never got, while this simpler one
/// already shipped in Phase 3 and is live on the Employee dashboard. Two different "Productivity
/// Score" numbers for the same employee on two different screens would be confusing, so this
/// report stays aligned with what's already shipped.</summary>
public record EmployeePerformanceReportDto(
    long EmployeeId,
    string FullName,
    string? CountryName,
    string DepartmentName,
    string JobTitle,
    int AssignedTasks,
    int CompletedTasks,
    int PendingTasks,
    int DelayedTasks,
    double? AverageCompletionDays,
    int ProductivityScore,
    IReadOnlyList<WeeklyTaskCountDto> WeeklyCompletionTrend,
    IReadOnlyList<MonthlyTaskCountDto> MonthlyCompletionTrend);
