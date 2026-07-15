using Microsoft.AspNetCore.Identity;
using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Identity;

/// <summary>Thin wrapper around ASP.NET Core Identity's PasswordHasher&lt;TUser&gt; (PBKDF2) —
/// used purely for its hashing algorithm, not the rest of Identity's user/role machinery.</summary>
public class PasswordHasherService : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password) => _hasher.HashPassword(null!, password);

    public bool Verify(string password, string hash) =>
        _hasher.VerifyHashedPassword(null!, hash, password) != PasswordVerificationResult.Failed;
}
