namespace Szeits.Application.Features.Reports.DTOs;

/// <summary>Role-agnostic: HR, Admin, and SuperAdmin all hold reports.viewDashboard and see the
/// same data, so there's no per-role variant — the permission check alone gates access.</summary>
public record DashboardReportDto(
    int TotalCandidates,
    int TotalEmployees,
    int ActiveVacancies,
    int TotalApplications,
    int PendingReviews,
    int SelectedCandidates,
    int NewEmployeesLast30Days,
    int ActiveTasks,
    int CompletedTasks,
    int DelayedTasks,
    IReadOnlyList<MonthlyCountDto> ApplicationsPerMonth,
    IReadOnlyList<StatusCountDto> HiringFunnel,
    IReadOnlyList<MonthlyTaskCompletionDto> TaskCompletionTrend);
