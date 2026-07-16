using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Departments.DTOs;
using Szeits.Domain.Entities;

namespace Szeits.Application.Features.Departments;

public class DepartmentService(IUnitOfWork unitOfWork) : IDepartmentService
{
    public async Task<IReadOnlyList<DepartmentDto>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken = default)
    {
        var departments = includeInactive
            ? await unitOfWork.Departments.ListAsync(cancellationToken: cancellationToken)
            : await unitOfWork.Departments.ListAsync(d => d.IsActive, cancellationToken: cancellationToken);

        return departments.OrderBy(d => d.Name).Select(ToDto).ToList();
    }

    public async Task<DepartmentDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var department = await GetOrThrowAsync(id, cancellationToken);
        return ToDto(department);
    }

    public async Task<DepartmentDto> CreateAsync(CreateDepartmentRequest request, CancellationToken cancellationToken = default)
    {
        if (await unitOfWork.Departments.AnyAsync(d => d.Name == request.Name, cancellationToken))
            throw new ConflictException($"A department named '{request.Name}' already exists.");

        var department = new Department
        {
            Name = request.Name,
            Description = request.Description,
            IsActive = true,
        };
        await unitOfWork.Departments.AddAsync(department, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(department);
    }

    public async Task<DepartmentDto> UpdateAsync(long id, UpdateDepartmentRequest request, CancellationToken cancellationToken = default)
    {
        var department = await GetOrThrowAsync(id, cancellationToken);

        if (department.Name != request.Name && await unitOfWork.Departments.AnyAsync(d => d.Name == request.Name, cancellationToken))
            throw new ConflictException($"A department named '{request.Name}' already exists.");

        department.Name = request.Name;
        department.Description = request.Description;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return ToDto(department);
    }

    public async Task DeactivateAsync(long id, CancellationToken cancellationToken = default)
    {
        var department = await GetOrThrowAsync(id, cancellationToken);
        department.IsActive = false;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ReactivateAsync(long id, CancellationToken cancellationToken = default)
    {
        var department = await GetOrThrowAsync(id, cancellationToken);
        department.IsActive = true;
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Department> GetOrThrowAsync(long id, CancellationToken cancellationToken) =>
        await unitOfWork.Departments.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Department), id);

    private static DepartmentDto ToDto(Department department) =>
        new(department.Id, department.Name, department.Description, department.IsActive);
}
