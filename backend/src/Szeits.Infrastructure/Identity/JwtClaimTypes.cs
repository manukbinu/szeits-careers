namespace Szeits.Infrastructure.Identity;

/// <summary>Custom claim type names used in the access token, shared between JwtTokenService
/// (writes them) and CurrentUserService (reads them).</summary>
public static class JwtClaimTypes
{
    public const string Permission = "perm";
    public const string CandidateId = "candidateId";
    public const string EmployeeId = "employeeId";
}
