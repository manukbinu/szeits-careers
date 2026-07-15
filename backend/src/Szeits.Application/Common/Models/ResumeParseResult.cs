namespace Szeits.Application.Common.Models;

/// <summary>Best-effort structured extraction from an uploaded resume. All fields are nullable
/// / empty-collection-safe since even a real AI engine won't always find every field, and the
/// Phase 0/2 stub deliberately leaves most of these empty for manual entry — see IResumeParser.</summary>
public class ResumeParseResult
{
    public string RawText { get; set; } = string.Empty;
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? MobileNumber { get; set; }
    public string? Address { get; set; }
    public string? Nationality { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? LinkedInUrl { get; set; }
    public string? PortfolioUrl { get; set; }
    public IReadOnlyList<string> Skills { get; set; } = [];
    public IReadOnlyList<ParsedEducation> Education { get; set; } = [];
    public IReadOnlyList<ParsedCertification> Certifications { get; set; } = [];
    public IReadOnlyList<ParsedExperience> Experience { get; set; } = [];
    public decimal? TotalYearsOfExperience { get; set; }
    public IReadOnlyList<ParsedProject> Projects { get; set; } = [];
    public IReadOnlyList<string> Languages { get; set; } = [];
}

public class ParsedEducation
{
    public string? InstitutionName { get; set; }
    public string? Degree { get; set; }
    public string? FieldOfStudy { get; set; }
}

public class ParsedCertification
{
    public string? Name { get; set; }
    public string? IssuingOrganization { get; set; }
}

public class ParsedExperience
{
    public string? CompanyName { get; set; }
    public string? JobTitle { get; set; }
    public bool IsCurrent { get; set; }
}

public class ParsedProject
{
    public string? ProjectName { get; set; }
    public string? Description { get; set; }
}
