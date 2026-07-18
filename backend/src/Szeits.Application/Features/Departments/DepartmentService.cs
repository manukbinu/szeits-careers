using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.Departments.DTOs;
using Szeits.Domain.Entities;

namespace Szeits.Application.Features.Departments;

public class DepartmentService(IUnitOfWork unitOfWork) : IDepartmentService
{
    public async Task<IReadOnlyList<DepartmentDto>> GetAllAsync(bool includeInactive, CancellationToken cancellationToken = default)
    {
        var departments = await unitOfWork.Departments.GetAllWithDetailsAsync(includeInactive, cancellationToken);
        return departments.Select(ToDto).ToList();
    }

    public async Task<DepartmentDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var department = await GetWithDetailsOrThrowAsync(id, cancellationToken);
        return ToDto(department);
    }

    public async Task<DepartmentDto> CreateAsync(CreateDepartmentRequest request, CancellationToken cancellationToken = default)
    {
        if (await unitOfWork.Departments.AnyAsync(d => d.Name == request.Name, cancellationToken))
            throw new ConflictException($"A department named '{request.Name}' already exists.");

        await EnsureManagerExistsAsync(request.ManagerEmployeeId, cancellationToken);

        var department = new Department
        {
            Name = request.Name,
            Description = request.Description,
            ManagerEmployeeId = request.ManagerEmployeeId,
            IsActive = true,
        };
        await unitOfWork.Departments.AddAsync(department, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(department.Id, cancellationToken);
    }

    public async Task<DepartmentDto> UpdateAsync(long id, UpdateDepartmentRequest request, CancellationToken cancellationToken = default)
    {
        var department = await GetOrThrowAsync(id, cancellationToken);

        if (department.Name != request.Name && await unitOfWork.Departments.AnyAsync(d => d.Name == request.Name, cancellationToken))
            throw new ConflictException($"A department named '{request.Name}' already exists.");

        await EnsureManagerExistsAsync(request.ManagerEmployeeId, cancellationToken);

        department.Name = request.Name;
        department.Description = request.Description;
        department.ManagerEmployeeId = request.ManagerEmployeeId;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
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

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var department = await GetOrThrowAsync(id, cancellationToken);

        if (await unitOfWork.Employees.AnyAsync(e => e.DepartmentId == id, cancellationToken))
            throw new ConflictException("Cannot delete this department: it still has employees assigned to it.");

        if (await unitOfWork.Projects.AnyAsync(p => p.DepartmentId == id, cancellationToken))
            throw new ConflictException("Cannot delete this department: it still has projects assigned to it.");

        unitOfWork.Departments.Remove(department);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureManagerExistsAsync(long? managerEmployeeId, CancellationToken cancellationToken)
    {
        if (managerEmployeeId is not null && await unitOfWork.Employees.GetByIdAsync(managerEmployeeId.Value, cancellationToken) is null)
            throw new NotFoundException(nameof(Employee), managerEmployeeId.Value);
    }

    private async Task<Department> GetOrThrowAsync(long id, CancellationToken cancellationToken) =>
        await unitOfWork.Departments.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Department), id);

    private async Task<Department> GetWithDetailsOrThrowAsync(long id, CancellationToken cancellationToken) =>
        await unitOfWork.Departments.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Department), id);

    private static DepartmentDto ToDto(Department department) => new(
        department.Id, department.Name, department.Description, department.IsActive,
        department.ManagerEmployeeId,
        department.ManagerEmployee is null ? null : $"{department.ManagerEmployee.User.FirstName} {department.ManagerEmployee.User.LastName}");
}
