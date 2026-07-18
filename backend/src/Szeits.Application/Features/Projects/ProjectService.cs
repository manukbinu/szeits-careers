using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Projects.DTOs;
using Szeits.Domain.Entities;

namespace Szeits.Application.Features.Projects;

public class ProjectService(IUnitOfWork unitOfWork) : IProjectService
{
    public async Task<IReadOnlyList<ProjectListItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var projects = await unitOfWork.Projects.GetAllWithDetailsAsync(cancellationToken);
        return projects.Select(ToListItemDto).ToList();
    }

    public async Task<ProjectDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var project = await GetOrThrowAsync(id, cancellationToken);
        return ToDto(project);
    }

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken cancellationToken = default)
    {
        await EnsureDepartmentAndOwnerExistAsync(request.DepartmentId, request.OwnerEmployeeId, cancellationToken);

        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            DepartmentId = request.DepartmentId,
            OwnerEmployeeId = request.OwnerEmployeeId,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
        };
        await unitOfWork.Projects.AddAsync(project, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(project.Id, cancellationToken);
    }

    public async Task<ProjectDto> UpdateAsync(long id, UpdateProjectRequest request, CancellationToken cancellationToken = default)
    {
        var project = await unitOfWork.Projects.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), id);

        await EnsureDepartmentAndOwnerExistAsync(request.DepartmentId, request.OwnerEmployeeId, cancellationToken);

        project.Name = request.Name;
        project.Description = request.Description;
        project.DepartmentId = request.DepartmentId;
        project.OwnerEmployeeId = request.OwnerEmployeeId;
        project.Status = request.Status;
        project.StartDate = request.StartDate;
        project.EndDate = request.EndDate;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var project = await unitOfWork.Projects.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), id);

        if (await unitOfWork.Tasks.AnyAsync(t => t.ProjectId == id, cancellationToken))
            throw new ConflictException("Cannot delete this project: it still has tasks assigned to it.");

        unitOfWork.Projects.Remove(project);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureDepartmentAndOwnerExistAsync(long? departmentId, long? ownerEmployeeId, CancellationToken cancellationToken)
    {
        if (departmentId is not null && await unitOfWork.Departments.GetByIdAsync(departmentId.Value, cancellationToken) is null)
            throw new NotFoundException(nameof(Department), departmentId.Value);

        if (ownerEmployeeId is not null && await unitOfWork.Employees.GetByIdAsync(ownerEmployeeId.Value, cancellationToken) is null)
            throw new NotFoundException(nameof(Employee), ownerEmployeeId.Value);
    }

    private async Task<Project> GetOrThrowAsync(long id, CancellationToken cancellationToken) =>
        await unitOfWork.Projects.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Project), id);

    private static ProjectListItemDto ToListItemDto(Project p) => new(
        p.Id, p.Name, p.Department?.Name, p.OwnerEmployee is null ? null : $"{p.OwnerEmployee.User.FirstName} {p.OwnerEmployee.User.LastName}", p.Status);

    private static ProjectDto ToDto(Project p) => new(
        p.Id, p.Name, p.Description, p.DepartmentId, p.Department?.Name,
        p.OwnerEmployeeId, p.OwnerEmployee is null ? null : $"{p.OwnerEmployee.User.FirstName} {p.OwnerEmployee.User.LastName}",
        p.Status, p.StartDate, p.EndDate);
}
