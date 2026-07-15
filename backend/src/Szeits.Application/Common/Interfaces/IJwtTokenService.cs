using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user, IReadOnlyList<string> roles, IReadOnlyList<string> permissions);

    /// <summary>Generates an opaque random token — reused for refresh tokens, email
    /// verification tokens, and password reset tokens (all stored hashed via HashToken).</summary>
    string GenerateSecureToken();

    string HashToken(string token);

    TimeSpan RefreshTokenLifetime { get; }
}
