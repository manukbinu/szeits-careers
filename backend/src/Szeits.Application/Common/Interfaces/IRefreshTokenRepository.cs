using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    /// <summary>Looks up by hash regardless of revoked/expired state — the caller needs to see
    /// revoked tokens too, to detect reuse (theft) rather than just treating them as "not found".</summary>
    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash, CancellationToken cancellationToken = default);

    Task RevokeAllActiveForUserAsync(long userId, string reason, CancellationToken cancellationToken = default);
}
