using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Szeits.Domain.Constants;

namespace Szeits.WebApi.Authorization;

/// <summary>Generates an AuthorizationPolicy on demand for any policy name that matches a
/// PermissionCodes value — [Authorize(Policy = PermissionCodes.VacanciesArchive)] works
/// without pre-registering 40+ AddPolicy() calls at startup. Falls back to the default
/// provider for anything else (e.g. plain role-based [Authorize(Roles = "...")]).</summary>
public class PermissionPolicyProvider(IOptions<AuthorizationOptions> options) : IAuthorizationPolicyProvider
{
    private readonly DefaultAuthorizationPolicyProvider _fallbackProvider = new(options);

    private static readonly HashSet<string> KnownPermissionCodes = typeof(PermissionCodes)
        .GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
        .Where(f => f.FieldType == typeof(string))
        .Select(f => (string)f.GetValue(null)!)
        .ToHashSet();

    public Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (KnownPermissionCodes.Contains(policyName))
        {
            var policy = new AuthorizationPolicyBuilder()
                .AddRequirements(new PermissionRequirement(policyName))
                .Build();
            return Task.FromResult<AuthorizationPolicy?>(policy);
        }

        return _fallbackProvider.GetPolicyAsync(policyName);
    }

    public Task<AuthorizationPolicy> GetDefaultPolicyAsync() => _fallbackProvider.GetDefaultPolicyAsync();
    public Task<AuthorizationPolicy?> GetFallbackPolicyAsync() => _fallbackProvider.GetFallbackPolicyAsync();
}
