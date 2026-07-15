namespace Szeits.Application.Features.Auth.DTOs;

public record CurrentUserDto(
    long Id,
    string Email,
    string FirstName,
    string LastName,
    string? ProfilePictureUrl,
    IReadOnlyList<string> Roles,
    IReadOnlyList<string> Permissions);

public record LoginResponse(string AccessToken, CurrentUserDto User);

public record RefreshTokenResponse(string AccessToken);
