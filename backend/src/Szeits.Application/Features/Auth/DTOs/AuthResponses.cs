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
    ResumeParseStatus? ResumeParseStatus);

public record LoginResponse(string AccessToken, CurrentUserDto User);

public record RefreshTokenResponse(string AccessToken);
