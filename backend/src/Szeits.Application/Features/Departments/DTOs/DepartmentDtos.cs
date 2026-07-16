namespace Szeits.Application.Features.Departments.DTOs;

public record DepartmentDto(long Id, string Name, string? Description, bool IsActive);

public record CreateDepartmentRequest(string Name, string? Description);

public record UpdateDepartmentRequest(string Name, string? Description);
