using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Projects.DTOs;

public record ProjectDto(
    long Id,
    string Name,
    string? Description,
    long? DepartmentId,
    string? DepartmentName,
    long? OwnerEmployeeId,
    string? OwnerEmployeeName,
    ProjectStatus Status,
    DateOnly? StartDate,
    DateOnly? EndDate);

public record ProjectListItemDto(
    long Id,
    string Name,
    string? DepartmentName,
    string? OwnerEmployeeName,
    ProjectStatus Status);

public record CreateProjectRequest(
    string Name,
    string? Description,
    long? DepartmentId,
    long? OwnerEmployeeId,
    DateOnly? StartDate,
    DateOnly? EndDate);

public record UpdateProjectRequest(
    string Name,
    string? Description,
    long? DepartmentId,
    long? OwnerEmployeeId,
    ProjectStatus Status,
    DateOnly? StartDate,
    DateOnly? EndDate);
