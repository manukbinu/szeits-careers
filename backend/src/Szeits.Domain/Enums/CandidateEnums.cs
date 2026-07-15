namespace Szeits.Domain.Enums;

/// <summary>Account-level standing, independent of any single application's ApplicationStatus.</summary>
public enum CandidateStanding
{
    Active,
    Inactive,
    Blacklisted
}

/// <summary>How a Candidate (or a specific JobApplication) entered the system. Shared by both
/// so recruitment-funnel analytics can exclude staff added directly by HR without an application.</summary>
public enum CandidateSource
{
    AppliedViaPortal,
    AddedByHR
}

/// <summary>Coarse filterable category; WorkAuthorizationDetails on Candidate carries the
/// country-specific free-text nuance (visa systems vary too widely for a fixed enum alone).</summary>
public enum WorkAuthorizationStatus
{
    CitizenOrPermanentResident,
    WorkVisaRequired,
    WorkVisaSponsored,
    Other
}

public enum ResumeParseStatus
{
    NotUploaded,
    Pending,
    Parsed,
    Failed,
    ManuallyReviewed
}

/// <summary>Used by both CandidateSkill and CandidateLanguage.</summary>
public enum ProficiencyLevel
{
    Beginner,
    Intermediate,
    Advanced,
    Expert
}
