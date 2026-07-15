using Microsoft.AspNetCore.Authorization;

namespace Szeits.WebApi.Authorization;

public class PermissionRequirement(string permissionCode) : IAuthorizationRequirement
{
    public string PermissionCode { get; } = permissionCode;
}
