using Szeits.Domain.Enums;

namespace Szeits.Application.Common.Models;

/// <summary>Staff-facing vacancy browse filter (VacanciesController).</summary>
public record VacancyFilter(long? DepartmentId, VacancyStatus? Status, string? SearchText);

/// <summary>Public careers-portal vacancy filter (CareersController, published-only).</summary>
public record PublicVacancyFilter(long? DepartmentId, EmploymentType? EmploymentType, WorkMode? WorkMode, string? LocationText);
