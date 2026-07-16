using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Accounts.DTOs;
using Szeits.Application.Features.AuditLogs;
using Szeits.Domain.Constants;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Accounts;

/// <summary>Super Admin's "create HR/Admin account" flow. New staff accounts are pre-verified
/// (admin-vouched) with an unusable placeholder password, MustChangePassword=true, and an
/// immediately-issued password-reset token so they land on the same reset-password screen a
/// forgotten-password flow would use — no separate invite-token machinery needed.</summary>
public class AccountService(
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IEmailService emailService,
    IAuditLogService auditLogService,
    TimeProvider timeProvider) : IAccountService
{
    private static readonly TimeSpan SetPasswordTokenLifetime = TimeSpan.FromHours(1);
    private static readonly string[] StaffRoleNames = [RoleNames.HR, RoleNames.Admin];

    public async Task<StaffAccountDto> CreateStaffAccountAsync(CreateStaffAccountRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        if (existing is not null)
            throw new ConflictException("An account with this email already exists.");

        var role = await unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == request.Role, cancellationToken)
            ?? throw new InvalidOperationException($"Role '{request.Role}' is not seeded.");

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var setPasswordToken = jwtTokenService.GenerateSecureToken();

        var user = new User
        {
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            // Unusable placeholder — a cryptographically random value nobody can know or guess.
            // The account is only usable once they follow the set-password link below.
            PasswordHash = passwordHasher.Hash(Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N")),
            IsEmailVerified = true, // admin-vouched
            IsActive = true,
            MustChangePassword = true,
            PasswordResetTokenHash = jwtTokenService.HashToken(setPasswordToken),
            PasswordResetTokenExpiresAt = now.Add(SetPasswordTokenLifetime),
        };
        await unitOfWork.Users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await unitOfWork.UserRoles.AddAsync(new UserRole { UserId = user.Id, RoleId = role.Id }, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailService.SendWelcomeStaffEmailAsync(user.Email, user.FirstName, role.Name, setPasswordToken, cancellationToken);
        await auditLogService.LogAsync(AuditAction.Created, nameof(User), user.Id, null, $"Email={user.Email}; Role={role.Name}", cancellationToken);

        return ToDto(user, role.Name);
    }

    public async Task<IReadOnlyList<StaffAccountDto>> GetStaffAccountsAsync(CancellationToken cancellationToken = default)
    {
        var users = await unitOfWork.Users.GetByRoleNamesAsync(StaffRoleNames, cancellationToken);
        return users.Select(u => ToDto(u, ResolveStaffRoleName(u))).ToList();
    }

    public async Task<StaffAccountDto> GetStaffAccountByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var user = await GetStaffUserOrThrowAsync(id, cancellationToken);
        return ToDto(user, ResolveStaffRoleName(user));
    }

    public async Task DeactivateStaffAccountAsync(long id, CancellationToken cancellationToken = default)
    {
        var user = await GetStaffUserOrThrowAsync(id, cancellationToken);
        user.IsActive = false;
        await unitOfWork.RefreshTokens.RevokeAllActiveForUserAsync(user.Id, "Account deactivated", cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ReactivateStaffAccountAsync(long id, CancellationToken cancellationToken = default)
    {
        var user = await GetStaffUserOrThrowAsync(id, cancellationToken);
        user.IsActive = true;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<User> GetStaffUserOrThrowAsync(long id, CancellationToken cancellationToken)
    {
        var user = await unitOfWork.Users.GetByIdWithRolesAsync(id, cancellationToken);
        if (user is null || !user.UserRoles.Any(ur => StaffRoleNames.Contains(ur.Role.Name)))
            throw new NotFoundException(nameof(User), id);

        return user;
    }

    private static string ResolveStaffRoleName(User user) =>
        user.UserRoles.Select(ur => ur.Role.Name).FirstOrDefault(StaffRoleNames.Contains) ?? "Unknown";

    private static StaffAccountDto ToDto(User user, string role) =>
        new(user.Id, user.Email, user.FirstName, user.LastName, role, user.IsActive, user.IsEmailVerified, user.CreatedAt);
}
