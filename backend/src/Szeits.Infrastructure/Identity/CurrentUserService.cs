using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Szeits.Application.Common.Interfaces;

namespace Szeits.Infrastructure.Identity;

public class CurrentUserService(IHttpContextAccessor httpContextAccessor) : ICurrentUserService
{
    private ClaimsPrincipal? Principal => httpContextAccessor.HttpContext?.User;

    public long? UserId
    {
        get
        {
            var value = Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            return long.TryParse(value, out var id) ? id : null;
        }
    }

    public long? CandidateId
    {
        get
        {
            var value = Principal?.FindFirstValue(JwtClaimTypes.CandidateId);
            return long.TryParse(value, out var id) ? id : null;
        }
    }

    public long? EmployeeId
    {
        get
        {
            var value = Principal?.FindFirstValue(JwtClaimTypes.EmployeeId);
            return long.TryParse(value, out var id) ? id : null;
        }
    }

    public IReadOnlyList<string> Roles =>
        Principal?.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList() ?? [];

    public IReadOnlyList<string> Permissions =>
        Principal?.FindAll(JwtClaimTypes.Permission).Select(c => c.Value).ToList() ?? [];

    public bool IsInRole(string role) => Principal?.IsInRole(role) ?? false;

    public bool HasPermission(string permissionCode) =>
        Principal?.HasClaim(JwtClaimTypes.Permission, permissionCode) ?? false;

    public string? IpAddress => httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

    public string? UserAgent => httpContextAccessor.HttpContext?.Request.Headers.UserAgent.ToString() is { Length: > 0 } value ? value : null;
}
