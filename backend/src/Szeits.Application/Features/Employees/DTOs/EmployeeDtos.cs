using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Employees.DTOs;

public record EmployeeDto(
    long Id,
    string EmployeeCode,
    string FullName,
    string Email,
    string JobTitle,
    long DepartmentId,
    string DepartmentName,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    DateOnly HireDate,
    DateOnly? TerminationDate,
    EmploymentStatus EmploymentStatus,
    long? ManagerId,
    string? ManagerName,
    long? CountryId,
    long? TimeZoneId,
    string? WorkEmail,
    decimal? BaseSalary,
    string? SalaryCurrency);

public record EmployeeListItemDto(
    long Id,
    string EmployeeCode,
    string FullName,
    string Email,
    string JobTitle,
    string DepartmentName,
    EmploymentStatus EmploymentStatus);

public record DirectAddEmployeeRequest(
    string Email,
    string FirstName,
    string LastName,
    long DepartmentId,
    string JobTitle,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    DateOnly HireDate,
    long? ManagerId);

public record ConvertToEmployeeRequest(
    long DepartmentId,
    string JobTitle,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    DateOnly HireDate,
    long? ManagerId);

public record UpdateEmployeeRequest(
    string JobTitle,
    long DepartmentId,
    long? ManagerId,
    EmploymentType EmploymentType,
    WorkMode WorkMode,
    EmploymentStatus EmploymentStatus,
    long? CountryId,
    long? TimeZoneId,
    string? WorkEmail,
    decimal? BaseSalary,
    string? SalaryCurrency);

public record TerminateEmployeeRequest(DateOnly TerminationDate, string? Reason);
