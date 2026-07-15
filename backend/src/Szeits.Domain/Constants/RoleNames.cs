namespace Szeits.Domain.Constants;

/// <summary>Fixed role set, seeded with fixed IDs 1-5 in DbInitializer. Nothing in the UI ever
/// creates a role beyond these five.</summary>
public static class RoleNames
{
    public const string SuperAdmin = "SuperAdmin";
    public const string HR = "HR";
    public const string Admin = "Admin";
    public const string Employee = "Employee";
    public const string Candidate = "Candidate";

    public static readonly IReadOnlyList<string> All = [SuperAdmin, HR, Admin, Employee, Candidate];
}
