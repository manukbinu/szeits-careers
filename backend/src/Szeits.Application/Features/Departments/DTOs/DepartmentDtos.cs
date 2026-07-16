namespace Szeits.Application.Features.Departments.DTOs;

public record DepartmentDto(long Id, string Name, string? Description, bool IsActive, long? ManagerEmployeeId, string? ManagerEmployeeName);

public record CreateDepartmentRequest(string Name, string? Description, long? ManagerEmployeeId);

public record UpdateDepartmentRequest(string Name, string? Description, long? ManagerEmployeeId);
