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
    EmploymentStatus EmploymentStatus,
    long? ManagerId,
    string? ManagerName);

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
