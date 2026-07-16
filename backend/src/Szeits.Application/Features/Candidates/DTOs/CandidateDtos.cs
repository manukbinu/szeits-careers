using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Candidates.DTOs;

public record EducationDto(long Id, string InstitutionName, string Degree, string FieldOfStudy, DateOnly StartDate, DateOnly? EndDate, string? GradeOrGpa);

public record EducationRequest(string InstitutionName, string Degree, string FieldOfStudy, DateOnly StartDate, DateOnly? EndDate, string? GradeOrGpa);

public record ExperienceDto(long Id, string CompanyName, string JobTitle, DateOnly StartDate, DateOnly? EndDate, bool IsCurrent, string? Description, string? Location);

public record ExperienceRequest(string CompanyName, string JobTitle, DateOnly StartDate, DateOnly? EndDate, bool IsCurrent, string? Description, string? Location);

public record CertificationDto(long Id, string Name, string IssuingOrganization, DateOnly IssueDate, DateOnly? ExpiryDate, string? CredentialId, string? CredentialUrl);

public record CertificationRequest(string Name, string IssuingOrganization, DateOnly IssueDate, DateOnly? ExpiryDate, string? CredentialId, string? CredentialUrl);

public record CandidateLanguageDto(long Id, string LanguageName, ProficiencyLevel? ProficiencyLevel);

public record CandidateLanguageRequest(string LanguageName, ProficiencyLevel? ProficiencyLevel);

public record CandidateProjectDto(long Id, string ProjectName, string? Description, string? TechnologiesUsed, string? ProjectUrl, DateOnly? StartDate, DateOnly? EndDate);

public record CandidateProjectRequest(string ProjectName, string? Description, string? TechnologiesUsed, string? ProjectUrl, DateOnly? StartDate, DateOnly? EndDate);

public record CandidateSkillDto(long SkillId, string SkillName, ProficiencyLevel? ProficiencyLevel, decimal? YearsOfExperience);

public record CandidateSkillRequest(long SkillId, ProficiencyLevel? ProficiencyLevel, decimal? YearsOfExperience);

public record CandidateProfileDto(
    long Id,
    string FirstName,
    string LastName,
    string Email,
    long? CountryId,
    string? CountryName,
    long? NationalityCountryId,
    string? NationalityCountryName,
    string? PhoneCountryCode,
    string? StateProvince,
    string? City,
    string? Address,
    long? TimeZoneId,
    string? TimeZoneDisplayName,
    WorkAuthorizationStatus? WorkAuthorizationStatus,
    string? WorkAuthorizationDetails,
    string? CurrentJobTitle,
    string? CurrentCompany,
    decimal? YearsOfExperience,
    string? PreferredLocation,
    WorkMode? EmploymentPreference,
    string? LinkedInUrl,
    string? PortfolioUrl,
    decimal? CurrentSalary,
    decimal? ExpectedSalary,
    string? SalaryCurrency,
    int? NoticePeriodDays,
    string? ResumeFileName,
    DateTime? ResumeUploadedAt,
    ResumeParseStatus ResumeParseStatus,
    string? Summary,
    CandidateStanding Standing,
    IReadOnlyList<EducationDto> Education,
    IReadOnlyList<ExperienceDto> Experience,
    IReadOnlyList<CertificationDto> Certifications,
    IReadOnlyList<CandidateLanguageDto> Languages,
    IReadOnlyList<CandidateProjectDto> Projects,
    IReadOnlyList<CandidateSkillDto> Skills);

public record CandidateListItemDto(
    long Id,
    string FirstName,
    string LastName,
    string Email,
    string? CurrentJobTitle,
    decimal? YearsOfExperience,
    string? CountryName,
    CandidateStanding Standing);

public record UpdateCandidateProfileRequest(
    long? CountryId,
    long? NationalityCountryId,
    string? PhoneCountryCode,
    string? StateProvince,
    string? City,
    string? Address,
    long? TimeZoneId,
    WorkAuthorizationStatus? WorkAuthorizationStatus,
    string? WorkAuthorizationDetails,
    string? CurrentJobTitle,
    string? CurrentCompany,
    decimal? YearsOfExperience,
    string? PreferredLocation,
    WorkMode? EmploymentPreference,
    string? LinkedInUrl,
    string? PortfolioUrl,
    decimal? CurrentSalary,
    decimal? ExpectedSalary,
    string? SalaryCurrency,
    int? NoticePeriodDays,
    string? Summary,
    IReadOnlyList<EducationRequest> Education,
    IReadOnlyList<ExperienceRequest> Experience,
    IReadOnlyList<CertificationRequest> Certifications,
    IReadOnlyList<CandidateLanguageRequest> Languages,
    IReadOnlyList<CandidateProjectRequest> Projects,
    IReadOnlyList<CandidateSkillRequest> Skills);
