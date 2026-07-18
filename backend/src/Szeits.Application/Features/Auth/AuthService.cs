using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Auth.DTOs;
using Szeits.Domain.Constants;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Auth;

public class AuthService(
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IEmailService emailService,
    TimeProvider timeProvider) : IAuthService
{
    private static readonly TimeSpan EmailVerificationTokenLifetime = TimeSpan.FromHours(24);
    private static readonly TimeSpan PasswordResetTokenLifetime = TimeSpan.FromHours(1);

    public async Task RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        if (existing is not null)
            throw new ConflictException("An account with this email already exists.");

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var verificationToken = jwtTokenService.GenerateSecureToken();

        var user = new User
        {
            Email = request.Email,
            PasswordHash = passwordHasher.Hash(request.Password),
            FirstName = request.FirstName,
            LastName = request.LastName,
            IsEmailVerified = false,
            EmailVerificationTokenHash = jwtTokenService.HashToken(verificationToken),
            EmailVerificationTokenExpiresAt = now.Add(EmailVerificationTokenLifetime),
            IsActive = true,
        };
        await unitOfWork.Users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        // Minimal Candidate profile — Phase 2 replaces the registration UI with the spec's
        // real "resume-first" flow (CV upload, AI parse, review) built on top of this account.
        var candidate = new Candidate
        {
            UserId = user.Id,
            Standing = CandidateStanding.Active,
            Source = CandidateSource.AppliedViaPortal,
            ResumeParseStatus = ResumeParseStatus.NotUploaded,
        };
        await unitOfWork.Candidates.AddAsync(candidate, cancellationToken);

        var candidateRole = await unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.Candidate, cancellationToken)
            ?? throw new InvalidOperationException($"Role '{RoleNames.Candidate}' is not seeded.");
        await AddUserRoleAsync(user.Id, candidateRole.Id, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailService.SendVerificationEmailAsync(user.Email, user.FirstName, verificationToken, cancellationToken);
    }

    public async Task<(LoginResponse Response, string RefreshToken)> LoginAsync(LoginRequest request, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByEmailWithRolesAsync(request.Email, cancellationToken);

        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            throw new AuthenticationException(AuthenticationException.Codes.InvalidCredentials, "Invalid email or password.");

        if (!user.IsEmailVerified)
            throw new AuthenticationException(AuthenticationException.Codes.EmailNotVerified, "Please verify your email before logging in.");

        if (!user.IsActive)
            throw new AuthenticationException(AuthenticationException.Codes.AccountInactive, "This account has been deactivated.");

        var now = timeProvider.GetUtcNow().UtcDateTime;
        user.LastLoginAt = now;

        var (accessToken, rawRefreshToken) = await IssueTokensAsync(user, ipAddress, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return (new LoginResponse(accessToken, BuildCurrentUserDto(user)), rawRefreshToken);
    }

    public async Task<(RefreshTokenResponse Response, string RefreshToken)> RefreshTokenAsync(string refreshToken, string? ipAddress, CancellationToken cancellationToken = default)
    {
        var presentedHash = jwtTokenService.HashToken(refreshToken);
        var existingToken = await unitOfWork.RefreshTokens.GetByTokenHashAsync(presentedHash, cancellationToken);

        if (existingToken is null)
            throw new AuthenticationException(AuthenticationException.Codes.InvalidToken, "Invalid refresh token.");

        var now = timeProvider.GetUtcNow().UtcDateTime;

        if (existingToken.RevokedAt is not null)
        {
            // A revoked token being presented again means it was stolen and used by someone
            // else after the legitimate rotation — burn every session for this user.
            await unitOfWork.RefreshTokens.RevokeAllActiveForUserAsync(existingToken.UserId, "Reuse of revoked token detected", cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw new AuthenticationException(AuthenticationException.Codes.InvalidToken, "Session invalidated — please log in again.");
        }

        if (existingToken.ExpiresAt <= now)
            throw new AuthenticationException(AuthenticationException.Codes.InvalidToken, "Refresh token has expired — please log in again.");

        var user = await unitOfWork.Users.GetByIdWithRolesAsync(existingToken.UserId, cancellationToken);
        if (user is null || !user.IsActive)
            throw new AuthenticationException(AuthenticationException.Codes.AccountInactive, "This account is no longer active.");

        var (accessToken, rawRefreshToken, newTokenHash) = await IssueTokensInternalAsync(user, ipAddress, cancellationToken);

        existingToken.RevokedAt = now;
        existingToken.RevokedByIp = ipAddress;
        existingToken.ReplacedByTokenHash = newTokenHash;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return (new RefreshTokenResponse(accessToken), rawRefreshToken);
    }

    public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
    {
        var hash = jwtTokenService.HashToken(refreshToken);
        var existingToken = await unitOfWork.RefreshTokens.GetByTokenHashAsync(hash, cancellationToken);

        if (existingToken is not null && existingToken.RevokedAt is null)
        {
            existingToken.RevokedAt = timeProvider.GetUtcNow().UtcDateTime;
            existingToken.ReasonRevoked = "User logout";
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task LogoutAllAsync(long userId, CancellationToken cancellationToken = default)
    {
        await unitOfWork.RefreshTokens.RevokeAllActiveForUserAsync(userId, "User logout — all sessions", cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task VerifyEmailAsync(VerifyEmailRequest request, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        if (user is null || !IsTokenValid(user.EmailVerificationTokenHash, user.EmailVerificationTokenExpiresAt, request.Token, now))
            throw new AuthenticationException(AuthenticationException.Codes.InvalidToken, "Invalid or expired verification link.");

        user.IsEmailVerified = true;
        user.EmailVerificationTokenHash = null;
        user.EmailVerificationTokenExpiresAt = null;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ResendVerificationEmailAsync(ResendVerificationEmailRequest request, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null || user.IsEmailVerified) return; // anti-enumeration: always "succeed" silently

        var token = jwtTokenService.GenerateSecureToken();
        user.EmailVerificationTokenHash = jwtTokenService.HashToken(token);
        user.EmailVerificationTokenExpiresAt = timeProvider.GetUtcNow().UtcDateTime.Add(EmailVerificationTokenLifetime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailService.SendVerificationEmailAsync(user.Email, user.FirstName, token, cancellationToken);
    }

    public async Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null) return; // anti-enumeration: always "succeed" silently

        var token = jwtTokenService.GenerateSecureToken();
        user.PasswordResetTokenHash = jwtTokenService.HashToken(token);
        user.PasswordResetTokenExpiresAt = timeProvider.GetUtcNow().UtcDateTime.Add(PasswordResetTokenLifetime);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailService.SendPasswordResetEmailAsync(user.Email, user.FirstName, token, cancellationToken);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        var now = timeProvider.GetUtcNow().UtcDateTime;

        if (user is null || !IsTokenValid(user.PasswordResetTokenHash, user.PasswordResetTokenExpiresAt, request.Token, now))
            throw new AuthenticationException(AuthenticationException.Codes.InvalidToken, "Invalid or expired reset link.");

        user.PasswordHash = passwordHasher.Hash(request.NewPassword);
        user.PasswordResetTokenHash = null;
        user.PasswordResetTokenExpiresAt = null;
        user.MustChangePassword = false;

        await unitOfWork.RefreshTokens.RevokeAllActiveForUserAsync(user.Id, "Password reset", cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ChangePasswordAsync(long userId, ChangePasswordRequest request, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), userId);

        if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
            throw new AuthenticationException(AuthenticationException.Codes.InvalidCredentials, "Current password is incorrect.");

        user.PasswordHash = passwordHasher.Hash(request.NewPassword);
        user.MustChangePassword = false;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<CurrentUserDto> UpdateProfileAsync(long userId, UpdateProfileRequest request, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByIdWithRolesAsync(userId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), userId);

        user.FirstName = request.FirstName;
        user.LastName = request.LastName;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return BuildCurrentUserDto(user);
    }

    public async Task<CurrentUserDto> GetCurrentUserAsync(long userId, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByIdWithRolesAsync(userId, cancellationToken)
            ?? throw new NotFoundException(nameof(User), userId);

        return BuildCurrentUserDto(user);
    }

    private async Task<(string AccessToken, string RawRefreshToken)> IssueTokensAsync(User user, string? ipAddress, CancellationToken cancellationToken)
    {
        var (accessToken, rawRefreshToken, _) = await IssueTokensInternalAsync(user, ipAddress, cancellationToken);
        return (accessToken, rawRefreshToken);
    }

    private async Task<(string AccessToken, string RawRefreshToken, string NewTokenHash)> IssueTokensInternalAsync(User user, string? ipAddress, CancellationToken cancellationToken)
    {
        var roles = GetRoles(user);
        var permissions = GetPermissions(user);
        var accessToken = jwtTokenService.GenerateAccessToken(user, roles, permissions);

        var rawRefreshToken = jwtTokenService.GenerateSecureToken();
        var tokenHash = jwtTokenService.HashToken(rawRefreshToken);

        await unitOfWork.RefreshTokens.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            TokenHash = tokenHash,
            ExpiresAt = timeProvider.GetUtcNow().UtcDateTime.Add(jwtTokenService.RefreshTokenLifetime),
            CreatedByIp = ipAddress,
        }, cancellationToken);

        return (accessToken, rawRefreshToken, tokenHash);
    }

    private async Task AddUserRoleAsync(long userId, long roleId, CancellationToken cancellationToken)
    {
        // UserRole has no dedicated repository (Phase 1 doesn't need one elsewhere yet) — added
        // directly through the Users repository's underlying context via a plain entity add.
        await unitOfWork.UserRoles.AddAsync(new UserRole { UserId = userId, RoleId = roleId }, cancellationToken);
    }

    private static CurrentUserDto BuildCurrentUserDto(User user) =>
        new(user.Id, user.Email, user.FirstName, user.LastName, user.ProfilePictureUrl, GetRoles(user), GetPermissions(user), user.Candidate?.ResumeParseStatus, user.Employee?.Id);

    private static List<string> GetRoles(User user) =>
        user.UserRoles.Select(ur => ur.Role.Name).Distinct().ToList();

    private static List<string> GetPermissions(User user) =>
        user.UserRoles.SelectMany(ur => ur.Role.RolePermissions.Select(rp => rp.Permission.Code)).Distinct().ToList();

    private bool IsTokenValid(string? storedHash, DateTime? expiresAt, string presentedToken, DateTime now) =>
        storedHash is not null
        && expiresAt is not null
        && expiresAt > now
        && storedHash == jwtTokenService.HashToken(presentedToken);
}
