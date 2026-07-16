using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Auth.DTOs;

public record CurrentUserDto(
    long Id,
    string Email,
    string FirstName,
    string LastName,
    string? ProfilePictureUrl,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions,
    /// <summary>Null for non-candidates. Drives the frontend's candidateOnboardingCompleteGuard —
    /// the candidate dashboard is unreachable until this is ManuallyReviewed.</summary>
    ResumeParseStatus? ResumeParseStatus,
    /// <summary>Null for non-employees. Lets the Employee-role frontend call
    /// GET /reports/employee-performance/{employeeId} for its own "My Performance" screen
    /// without a separate "me" route — the same id an Employee can already view per
    /// reports.viewOwnPerformance.</summary>
    long? EmployeeId);

public record LoginResponse(string AccessToken, CurrentUserDto User);

public record RefreshTokenResponse(string AccessToken);
