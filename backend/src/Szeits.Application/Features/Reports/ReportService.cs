using FluentValidation;
using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Reports.DTOs;
using Szeits.Domain.Constants;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Reports;

public class ReportService(
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUserService,
    TimeProvider timeProvider,
    IPdfExportService pdfExportService,
    IExcelExportService excelExportService,
    ICsvExportService csvExportService) : IReportService
{
    public async Task<DashboardReportDto> GetDashboardReportAsync(CancellationToken cancellationToken = default)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var sixMonthsAgoUtc = now.AddMonths(-5);

        // Sequential awaits, deliberately not Task.WhenAll: every repo shares one scoped
        // DbContext per request, and EF Core throws if concurrent operations run against the
        // same context instance.
        var totalCandidates = await unitOfWork.Candidates.CountAsync(c => c.Source == CandidateSource.AppliedViaPortal, cancellationToken);
        var totalEmployees = await unitOfWork.Employees.CountAsync(e => e.EmploymentStatus != EmploymentStatus.Terminated && e.EmploymentStatus != EmploymentStatus.Resigned, cancellationToken);
        var activeVacancies = await unitOfWork.Vacancies.CountAsync(v => v.Status == VacancyStatus.Published, cancellationToken);
        var totalApplications = await unitOfWork.Applications.CountAsync(_ => true, cancellationToken);
        var pendingReviews = await unitOfWork.Applications.CountAsync(a => a.Status == ApplicationStatus.Applied || a.Status == ApplicationStatus.UnderReview, cancellationToken);
        var selectedCandidates = await unitOfWork.Applications.CountAsync(a => a.Status == ApplicationStatus.Selected || a.Status == ApplicationStatus.OfferReleased || a.Status == ApplicationStatus.Joined, cancellationToken);
        var newEmployeesLast30Days = await unitOfWork.Employees.CountAsync(e => e.HireDate >= today.AddDays(-30), cancellationToken);
        var activeTasks = await unitOfWork.Tasks.CountAsync(t => t.Status != TaskItemStatus.Completed, cancellationToken);
        var completedTasks = await unitOfWork.Tasks.CountAsync(t => t.Status == TaskItemStatus.Completed, cancellationToken);
        var delayedTasks = await unitOfWork.Tasks.CountAsync(t => t.Status != TaskItemStatus.Completed && t.DueDate != null && t.DueDate < today, cancellationToken);

        var applicationsPerMonth = await BuildApplicationsPerMonthAsync(sixMonthsAgoUtc, now, cancellationToken);
        var hiringFunnel = await BuildHiringFunnelAsync(cancellationToken);
        var taskCompletionTrend = await BuildTaskCompletionTrendAsync(sixMonthsAgoUtc, today, cancellationToken);

        return new DashboardReportDto(
            totalCandidates, totalEmployees, activeVacancies, totalApplications,
            pendingReviews, selectedCandidates, newEmployeesLast30Days,
            activeTasks, completedTasks, delayedTasks,
            applicationsPerMonth, hiringFunnel, taskCompletionTrend);
    }

    private async Task<IReadOnlyList<MonthlyCountDto>> BuildApplicationsPerMonthAsync(DateTime rangeStart, DateTime now, CancellationToken cancellationToken)
    {
        var applications = await unitOfWork.Applications.ListAsync(a => a.AppliedAt >= rangeStart, cancellationToken: cancellationToken);
        var counts = applications
            .GroupBy(a => (a.AppliedAt.Year, a.AppliedAt.Month))
            .ToDictionary(g => g.Key, g => g.Count());

        return BuildMonthBuckets(now, 6, (year, month) => counts.GetValueOrDefault((year, month)))
            .Select(entry => new MonthlyCountDto(entry.Year, entry.Month, entry.Value))
            .ToList();
    }

    private async Task<IReadOnlyList<StatusCountDto>> BuildHiringFunnelAsync(CancellationToken cancellationToken)
    {
        var applications = await unitOfWork.Applications.ListAsync(cancellationToken: cancellationToken);
        var counts = applications.GroupBy(a => a.Status).ToDictionary(g => g.Key, g => g.Count());

        return Enum.GetValues<ApplicationStatus>()
            .Select(status => new StatusCountDto(status.ToString(), counts.GetValueOrDefault(status)))
            .ToList();
    }

    private async Task<IReadOnlyList<MonthlyTaskCompletionDto>> BuildTaskCompletionTrendAsync(DateTime rangeStartUtc, DateOnly today, CancellationToken cancellationToken)
    {
        var rangeStartDate = DateOnly.FromDateTime(rangeStartUtc);
        var tasks = await unitOfWork.Tasks.ListAsync(
            t => (t.CompletedAt != null && t.CompletedAt >= rangeStartUtc) || (t.DueDate != null && t.DueDate >= rangeStartDate),
            cancellationToken: cancellationToken);

        var completedByMonth = tasks
            .Where(t => t.CompletedAt is not null)
            .GroupBy(t => (t.CompletedAt!.Value.Year, t.CompletedAt.Value.Month))
            .ToDictionary(g => g.Key, g => g.Count());

        var notCompletedByMonth = tasks
            .Where(t => t.Status != TaskItemStatus.Completed && t.DueDate is not null)
            .GroupBy(t => (t.DueDate!.Value.Year, t.DueDate.Value.Month))
            .ToDictionary(g => g.Key, g => g.Count());

        return BuildMonthBuckets(rangeStartUtc.AddMonths(5), 6, (year, month) =>
                (completedByMonth.GetValueOrDefault((year, month)), notCompletedByMonth.GetValueOrDefault((year, month))))
            .Select(entry => new MonthlyTaskCompletionDto(entry.Year, entry.Month, entry.Value.Item1, entry.Value.Item2))
            .ToList();
    }

    public async Task<EmployeePerformanceReportDto> GetEmployeePerformanceAsync(long employeeId, CancellationToken cancellationToken = default)
    {
        EnsureCanViewPerformance(employeeId);

        var employee = await unitOfWork.Employees.GetByIdWithDetailsAsync(employeeId, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), employeeId);

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var tasks = await unitOfWork.Tasks.ListAsync(t => t.AssignedToEmployeeId == employeeId, cancellationToken: cancellationToken);

        var completedCount = tasks.Count(t => t.Status == TaskItemStatus.Completed);
        var activeCount = tasks.Count(t => t.Status != TaskItemStatus.Completed);
        var overdueCount = tasks.Count(t => t.Status != TaskItemStatus.Completed && t.DueDate is not null && t.DueDate < today);

        // Same formula as DashboardService.GetMyStatsAsync — see EmployeePerformanceReportDto's doc comment.
        var denominator = Math.Max(1, completedCount + activeCount + overdueCount);
        var productivityScore = (int)Math.Round(100.0 * completedCount / denominator);

        var completionDays = tasks
            .Where(t => t.Status == TaskItemStatus.Completed && t.CompletedAt is not null)
            .Select(t => (t.CompletedAt!.Value.Date - (t.StartDate?.ToDateTime(TimeOnly.MinValue) ?? t.CreatedAt.Date)).TotalDays)
            .Where(days => days >= 0)
            .ToList();
        double? averageCompletionDays = completionDays.Count > 0 ? Math.Round(completionDays.Average(), 1) : null;

        var weeklyTrend = BuildWeeklyCompletionTrend(tasks, today);
        var monthlyTrend = BuildMonthlyCompletionTrend(tasks, now);

        return new EmployeePerformanceReportDto(
            employee.Id,
            $"{employee.User.FirstName} {employee.User.LastName}",
            employee.Country?.Name,
            employee.Department.Name,
            employee.JobTitle,
            tasks.Count,
            completedCount,
            activeCount,
            overdueCount,
            averageCompletionDays,
            productivityScore,
            weeklyTrend,
            monthlyTrend);
    }

    private void EnsureCanViewPerformance(long employeeId)
    {
        if (currentUserService.HasPermission(PermissionCodes.ReportsViewAllPerformance)) return;

        if (currentUserService.HasPermission(PermissionCodes.ReportsViewOwnPerformance) && currentUserService.EmployeeId == employeeId) return;

        throw new ForbiddenAccessException("You do not have permission to view this employee's performance report.");
    }

    private static List<WeeklyTaskCountDto> BuildWeeklyCompletionTrend(List<TaskItem> tasks, DateOnly today)
    {
        var currentWeekStart = today.AddDays(-(int)today.DayOfWeek + (today.DayOfWeek == DayOfWeek.Sunday ? -6 : 1));
        var weekStarts = Enumerable.Range(0, 8).Select(i => currentWeekStart.AddDays(-7 * (7 - i))).ToList();

        var completedByWeek = tasks
            .Where(t => t.Status == TaskItemStatus.Completed && t.CompletedAt is not null)
            .GroupBy(t => WeekStartOf(DateOnly.FromDateTime(t.CompletedAt!.Value)))
            .ToDictionary(g => g.Key, g => g.Count());

        return weekStarts.Select(weekStart => new WeeklyTaskCountDto(weekStart, completedByWeek.GetValueOrDefault(weekStart))).ToList();
    }

    private static DateOnly WeekStartOf(DateOnly date) =>
        date.AddDays(-(int)date.DayOfWeek + (date.DayOfWeek == DayOfWeek.Sunday ? -6 : 1));

    private static List<MonthlyTaskCountDto> BuildMonthlyCompletionTrend(List<TaskItem> tasks, DateTime now)
    {
        var completedByMonth = tasks
            .Where(t => t.Status == TaskItemStatus.Completed && t.CompletedAt is not null)
            .GroupBy(t => (t.CompletedAt!.Value.Year, t.CompletedAt.Value.Month))
            .ToDictionary(g => g.Key, g => g.Count());

        return BuildMonthBuckets(now, 6, (year, month) => completedByMonth.GetValueOrDefault((year, month)))
            .Select(entry => new MonthlyTaskCountDto(entry.Year, entry.Month, entry.Value))
            .ToList();
    }

    /// <summary>Generates `count` consecutive calendar-month buckets ending at `endingAt`'s month
    /// (inclusive), oldest first, so chart x-axes always show a fixed-width window even for months
    /// with zero data.</summary>
    private static List<(int Year, int Month, TValue Value)> BuildMonthBuckets<TValue>(DateTime endingAt, int count, Func<int, int, TValue> valueSelector)
    {
        var buckets = new List<(int, int, TValue)>();
        for (var i = count - 1; i >= 0; i--)
        {
            var bucketDate = new DateTime(endingAt.Year, endingAt.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-i);
            buckets.Add((bucketDate.Year, bucketDate.Month, valueSelector(bucketDate.Year, bucketDate.Month)));
        }
        return buckets;
    }

    public async Task<(byte[] Content, string FileName, string ContentType)> ExportAsync(
        ReportExportType type, ReportExportFormat format, long? employeeId, CancellationToken cancellationToken = default)
    {
        if (type == ReportExportType.EmployeePerformance && employeeId is null)
            throw new ValidationException("employeeId is required when exporting an EmployeePerformance report.");

        var (title, headers, rows) = type switch
        {
            ReportExportType.Dashboard => await BuildDashboardExportRowsAsync(cancellationToken),
            ReportExportType.HiringFunnel => await BuildHiringFunnelExportRowsAsync(cancellationToken),
            ReportExportType.TaskCompletion => await BuildTaskCompletionExportRowsAsync(cancellationToken),
            ReportExportType.EmployeePerformance => await BuildEmployeePerformanceExportRowsAsync(employeeId!.Value, cancellationToken),
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };

        var fileNameStem = $"{ToKebabCase(type.ToString())}-report-{DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime):yyyyMMdd}";

        return format switch
        {
            ReportExportFormat.Pdf => (await pdfExportService.ExportAsync(title, headers, rows, r => r, cancellationToken), $"{fileNameStem}.pdf", "application/pdf"),
            ReportExportFormat.Csv => (await csvExportService.ExportAsync(headers, rows, r => r.Cast<object?>().ToList(), cancellationToken), $"{fileNameStem}.csv", "text/csv"),
            ReportExportFormat.Xlsx => (await excelExportService.ExportAsync(title, headers, rows, r => r.Cast<object?>().ToList(), cancellationToken), $"{fileNameStem}.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"),
            _ => throw new ArgumentOutOfRangeException(nameof(format), format, null)
        };
    }

    private async Task<(string Title, IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<string>> Rows)> BuildDashboardExportRowsAsync(CancellationToken cancellationToken)
    {
        var report = await GetDashboardReportAsync(cancellationToken);
        var headers = new[] { "Metric", "Value" };
        var rows = new List<IReadOnlyList<string>>
        {
            new[] { "Total Candidates", report.TotalCandidates.ToString() },
            new[] { "Total Employees", report.TotalEmployees.ToString() },
            new[] { "Active Vacancies", report.ActiveVacancies.ToString() },
            new[] { "Total Applications", report.TotalApplications.ToString() },
            new[] { "Pending Reviews", report.PendingReviews.ToString() },
            new[] { "Selected Candidates", report.SelectedCandidates.ToString() },
            new[] { "New Employees (30d)", report.NewEmployeesLast30Days.ToString() },
            new[] { "Active Tasks", report.ActiveTasks.ToString() },
            new[] { "Completed Tasks", report.CompletedTasks.ToString() },
            new[] { "Delayed Tasks", report.DelayedTasks.ToString() },
        };
        return ("Dashboard Summary", headers, rows);
    }

    private async Task<(string Title, IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<string>> Rows)> BuildHiringFunnelExportRowsAsync(CancellationToken cancellationToken)
    {
        var funnel = await BuildHiringFunnelAsync(cancellationToken);
        var headers = new[] { "Status", "Count" };
        var rows = funnel.Select(f => (IReadOnlyList<string>)new[] { f.Status, f.Count.ToString() }).ToList();
        return ("Hiring Funnel", headers, rows);
    }

    private async Task<(string Title, IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<string>> Rows)> BuildTaskCompletionExportRowsAsync(CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var today = DateOnly.FromDateTime(now);
        var trend = await BuildTaskCompletionTrendAsync(now.AddMonths(-5), today, cancellationToken);
        var headers = new[] { "Month", "Completed", "Not Completed" };
        var rows = trend.Select(t => (IReadOnlyList<string>)new[] { $"{t.Year}-{t.Month:00}", t.Completed.ToString(), t.NotCompleted.ToString() }).ToList();
        return ("Task Completion Trend", headers, rows);
    }

    private async Task<(string Title, IReadOnlyList<string> Headers, IReadOnlyList<IReadOnlyList<string>> Rows)> BuildEmployeePerformanceExportRowsAsync(long employeeId, CancellationToken cancellationToken)
    {
        var report = await GetEmployeePerformanceAsync(employeeId, cancellationToken);
        var headers = new[] { "Metric", "Value" };
        var rows = new List<IReadOnlyList<string>>
        {
            new[] { "Employee", report.FullName },
            new[] { "Department", report.DepartmentName },
            new[] { "Job Title", report.JobTitle },
            new[] { "Country", report.CountryName ?? "—" },
            new[] { "Assigned Tasks", report.AssignedTasks.ToString() },
            new[] { "Completed Tasks", report.CompletedTasks.ToString() },
            new[] { "Pending Tasks", report.PendingTasks.ToString() },
            new[] { "Delayed Tasks", report.DelayedTasks.ToString() },
            new[] { "Average Completion Days", report.AverageCompletionDays?.ToString("F1") ?? "—" },
            new[] { "Productivity Score", report.ProductivityScore.ToString() },
        };
        return ($"Employee Performance — {report.FullName}", headers, rows);
    }

    private static string ToKebabCase(string pascalCase) =>
        string.Concat(pascalCase.Select((c, i) => i > 0 && char.IsUpper(c) ? "-" + c : c.ToString())).ToLowerInvariant();
}
