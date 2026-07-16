using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Vacancies.DTOs;

public record VacancySkillDto(long SkillId, string SkillName, bool IsRequired);

public record VacancySkillRequest(long SkillId, bool IsRequired);

public record VacancyDto(
    long Id,
    string Title,
    string Slug,
    long DepartmentId,
    string DepartmentName,
    string Description,
    string? Responsibilities,
    string? Requirements,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    decimal? MinExperienceYears,
    decimal? MaxExperienceYears,
    string? Location,
    long? CountryId,
    string? CountryName,
    decimal? MinSalary,
    decimal? MaxSalary,
    string? SalaryCurrency,
    int OpeningsCount,
    VacancyStatus Status,
    DateTime? PostedAt,
    DateOnly? ClosingDate,
    IReadOnlyList<VacancySkillDto> RequiredSkills,
    int ApplicationsCount);

public record VacancyListItemDto(
    long Id,
    string Title,
    string Slug,
    string DepartmentName,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    VacancyStatus Status,
    int OpeningsCount,
    DateTime? PostedAt);

public record CreateVacancyRequest(
    string Title,
    long DepartmentId,
    string Description,
    string? Responsibilities,
    string? Requirements,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    decimal? MinExperienceYears,
    decimal? MaxExperienceYears,
    string? Location,
    long? CountryId,
    decimal? MinSalary,
    decimal? MaxSalary,
    string? SalaryCurrency,
    int OpeningsCount,
    DateOnly? ClosingDate,
    IReadOnlyList<VacancySkillRequest> RequiredSkills);

public record UpdateVacancyRequest(
    string Title,
    long DepartmentId,
    string Description,
    string? Responsibilities,
    string? Requirements,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    decimal? MinExperienceYears,
    decimal? MaxExperienceYears,
    string? Location,
    long? CountryId,
    decimal? MinSalary,
    decimal? MaxSalary,
    string? SalaryCurrency,
    int OpeningsCount,
    DateOnly? ClosingDate,
    IReadOnlyList<VacancySkillRequest> RequiredSkills);

public record PublicVacancyListItemDto(
    string Slug,
    string Title,
    string DepartmentName,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    string? Location,
    DateTime? PostedAt);

public record PublicVacancyDetailDto(
    string Slug,
    string Title,
    string DepartmentName,
    string Description,
    string? Responsibilities,
    string? Requirements,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    decimal? MinExperienceYears,
    decimal? MaxExperienceYears,
    string? Location,
    string? CountryName,
    decimal? MinSalary,
    decimal? MaxSalary,
    string? SalaryCurrency,
    DateOnly? ClosingDate,
    IReadOnlyList<VacancySkillDto> RequiredSkills);

public record PublicDepartmentDto(long Id, string Name);
