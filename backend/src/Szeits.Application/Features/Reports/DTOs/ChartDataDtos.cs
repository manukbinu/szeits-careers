namespace Szeits.Application.Features.Reports.DTOs;

public record MonthlyCountDto(int Year, int Month, int Count);

public record StatusCountDto(string Status, int Count);

public record MonthlyTaskCompletionDto(int Year, int Month, int Completed, int NotCompleted);

public record WeeklyTaskCountDto(DateOnly WeekStart, int Completed);

public record MonthlyTaskCountDto(int Year, int Month, int Completed);
