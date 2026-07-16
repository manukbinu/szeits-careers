namespace Szeits.Application.Common.Interfaces;

/// <summary>Reads the authenticated user's identity from the current HTTP context's claims.
/// Implemented in Infrastructure (depends on IHttpContextAccessor); consumed by the audit
/// interceptor and by Application-layer services for ownership checks.</summary>
public interface ICurrentUserService
{
    long? UserId { get; }
    long? CandidateId { get; }
    long? EmployeeId { get; }
    IReadOnlyList<string> Roles { get; }
    IReadOnlyList<string> Permissions { get; }
    bool IsInRole(string role);
    bool HasPermission(string permissionCode);

    /// <summary>Null outside an HTTP request (e.g. background work). Reflects the raw
    /// connection's remote address — behind a reverse proxy, requires UseForwardedHeaders in
    /// Program.cs to reflect the real client rather than the proxy's own loopback address.</summary>
    string? IpAddress { get; }
    string? UserAgent { get; }
}
