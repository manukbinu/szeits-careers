using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

public interface IJwtTokenService
{
    string GenerateAccessToken(User user, IReadOnlyList<string> roles, IReadOnlyList<string> permissions);
    string GenerateRefreshToken();
    string HashToken(string token);
}
