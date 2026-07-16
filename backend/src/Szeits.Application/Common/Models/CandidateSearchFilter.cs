namespace Szeits.Application.Common.Models;

/// <summary>HR-facing candidate browse/search filter (spec: Country, Skills, Experience,
/// Education, Availability, Location). "Education" is a simple text match, not a structured
/// taxonomy; "Availability" maps onto NoticePeriodDays.</summary>
public record CandidateSearchFilter(
    long? CountryId,
    IReadOnlyList<long>? SkillIds,
    decimal? MinYearsExperience,
    decimal? MaxYearsExperience,
    string? EducationText,
    int? MaxNoticePeriodDays,
    string? LocationText,
    string? SearchText);
