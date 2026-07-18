using Szeits.Application.Features.Auth.DTOs;

namespace Szeits.Application.Features.Auth;

public interface IAuthService
{
    Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default);

    Task<(LoginResponse Response, string RefreshToken)> LoginAsync(LoginRequest request, string? ipAddress, CancellationToken cancellationToken = default);

    Task<(RefreshTokenResponse Response, string RefreshToken)> RefreshTokenAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken = default);

    Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task LogoutAllAsync(long userId, CancellationToken cancellationToken = default);

    Task VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default);

    Task ResendVerificationEmailAsync(ResendVerificationEmailRequest request, CancellationToken cancellationToken = default);

    Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default);

    Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default);

    Task ChangePasswordAsync(long userId, ChangePasswordRequest request, CancellationToken cancellationToken = default);

    Task<CurrentUserDto> UpdateProfileAsync(long userId, UpdateProfileRequest request, CancellationToken cancellationToken = default);

    Task<CurrentUserDto> GetCurrentUserAsync(long userId, CancellationToken cancellationToken = default);
}
