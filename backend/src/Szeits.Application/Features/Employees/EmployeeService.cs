using Szeits.Application.Common.Exceptions;
using Szeits.Application.Common.Interfaces;
using Szeits.Application.Features.AuditLogs;
using Szeits.Application.Features.Employees.DTOs;
using Szeits.Domain.Constants;
using Szeits.Domain.Entities;
using Szeits.Domain.Enums;

namespace Szeits.Application.Features.Employees;

/// <summary>Minimal pulled-forward slice to bootstrap interviewers (zero Employee rows exist
/// otherwise). Direct-add follows AccountService's placeholder-password/welcome-email pattern
/// for a brand-new person; convert-to-employee promotes an existing Candidate (who already has
/// a working login) by adding the Employee role + row, no new credentials needed.</summary>
public class EmployeeService(
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher,
    IJwtTokenService jwtTokenService,
    IEmailService emailService,
    IAuditLogService auditLogService,
    TimeProvider timeProvider) : IEmployeeService
{
    private static readonly TimeSpan SetPasswordTokenLifetime = TimeSpan.FromHours(1);

    public async Task<EmployeeDto> DirectAddAsync(DirectAddEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await unitOfWork.Users.GetByEmailAsync(request.Email, cancellationToken);
        if (existing is not null)
            throw new ConflictException("An account with this email already exists.");

        await EnsureDepartmentAndManagerExistAsync(request.DepartmentId, request.ManagerId, cancellationToken);

        var employeeRole = await unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.Employee, cancellationToken)
            ?? throw new InvalidOperationException($"Role '{RoleNames.Employee}' is not seeded.");

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var setPasswordToken = jwtTokenService.GenerateSecureToken();

        var user = new User
        {
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PasswordHash = passwordHasher.Hash(Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N")),
            IsEmailVerified = true,
            IsActive = true,
            MustChangePassword = true,
            PasswordResetTokenHash = jwtTokenService.HashToken(setPasswordToken),
            PasswordResetTokenExpiresAt = now.Add(SetPasswordTokenLifetime),
        };
        await unitOfWork.Users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await unitOfWork.UserRoles.AddAsync(new UserRole { UserId = user.Id, RoleId = employeeRole.Id }, cancellationToken);

        var candidate = new Candidate
        {
            UserId = user.Id,
            Standing = CandidateStanding.Active,
            Source = CandidateSource.AddedByHR,
        };
        await unitOfWork.Candidates.AddAsync(candidate, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var employee = new Employee
        {
            UserId = user.Id,
            CandidateId = candidate.Id,
            EmployeeCode = await GenerateEmployeeCodeAsync(cancellationToken),
            DepartmentId = request.DepartmentId,
            JobTitle = request.JobTitle,
            ManagerId = request.ManagerId,
            EmploymentType = request.EmploymentType,
            WorkMode = request.WorkMode,
            HireDate = request.HireDate,
            EmploymentStatus = EmploymentStatus.Active,
        };
        await unitOfWork.Employees.AddAsync(employee, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await emailService.SendWelcomeStaffEmailAsync(user.Email, user.FirstName, RoleNames.Employee, setPasswordToken, cancellationToken);

        var withDetails = await unitOfWork.Employees.GetByIdWithDetailsAsync(employee.Id, cancellationToken);
        return ToDto(withDetails!);
    }

    public async Task<IReadOnlyList<EmployeeListItemDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var employees = await unitOfWork.Employees.GetAllWithDetailsAsync(cancellationToken);
        return employees.Select(ToListItemDto).ToList();
    }

    public async Task<EmployeeDto> ConvertCandidateToEmployeeAsync(long candidateId, ConvertToEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var candidate = await unitOfWork.Candidates.GetByIdAsync(candidateId, cancellationToken)
            ?? throw new NotFoundException(nameof(Candidate), candidateId);

        if (await unitOfWork.Employees.AnyAsync(e => e.CandidateId == candidateId, cancellationToken))
            throw new ConflictException("This candidate is already an employee.");

        await EnsureDepartmentAndManagerExistAsync(request.DepartmentId, request.ManagerId, cancellationToken);

        var employeeRole = await unitOfWork.Roles.FirstOrDefaultAsync(r => r.Name == RoleNames.Employee, cancellationToken)
            ?? throw new InvalidOperationException($"Role '{RoleNames.Employee}' is not seeded.");

        if (!await unitOfWork.UserRoles.AnyAsync(ur => ur.UserId == candidate.UserId && ur.RoleId == employeeRole.Id, cancellationToken))
            await unitOfWork.UserRoles.AddAsync(new UserRole { UserId = candidate.UserId, RoleId = employeeRole.Id }, cancellationToken);

        var employee = new Employee
        {
            UserId = candidate.UserId,
            CandidateId = candidate.Id,
            EmployeeCode = await GenerateEmployeeCodeAsync(cancellationToken),
            DepartmentId = request.DepartmentId,
            JobTitle = request.JobTitle,
            ManagerId = request.ManagerId,
            EmploymentType = request.EmploymentType,
            WorkMode = request.WorkMode,
            HireDate = request.HireDate,
            EmploymentStatus = EmploymentStatus.Active,
        };
        await unitOfWork.Employees.AddAsync(employee, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var withDetails = await unitOfWork.Employees.GetByIdWithDetailsAsync(employee.Id, cancellationToken);
        return ToDto(withDetails!);
    }

    public async Task<EmployeeDto> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var employee = await unitOfWork.Employees.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), id);
        return ToDto(employee);
    }

    public async Task<EmployeeDto> UpdateAsync(long id, UpdateEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await unitOfWork.Employees.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), id);

        await EnsureDepartmentAndManagerExistAsync(request.DepartmentId, request.ManagerId, cancellationToken);

        employee.JobTitle = request.JobTitle;
        employee.DepartmentId = request.DepartmentId;
        employee.ManagerId = request.ManagerId;
        employee.EmploymentType = request.EmploymentType;
        employee.WorkMode = request.WorkMode;
        employee.EmploymentStatus = request.EmploymentStatus;
        employee.CountryId = request.CountryId;
        employee.TimeZoneId = request.TimeZoneId;
        employee.WorkEmail = request.WorkEmail;
        employee.BaseSalary = request.BaseSalary;
        employee.SalaryCurrency = request.SalaryCurrency;
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<EmployeeDto> TerminateAsync(long id, TerminateEmployeeRequest request, CancellationToken cancellationToken = default)
    {
        var employee = await unitOfWork.Employees.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), id);

        var oldStatus = employee.EmploymentStatus;
        employee.EmploymentStatus = EmploymentStatus.Terminated;
        employee.TerminationDate = request.TerminationDate;
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await auditLogService.LogAsync(AuditAction.Updated, nameof(Employee), id, oldStatus.ToString(), EmploymentStatus.Terminated.ToString(), cancellationToken);

        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var employee = await unitOfWork.Employees.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Employee), id);

        if (await unitOfWork.Departments.AnyAsync(d => d.ManagerEmployeeId == id, cancellationToken))
            throw new ConflictException("Cannot delete this employee: they are set as a department manager.");

        if (await unitOfWork.Tasks.AnyAsync(t => t.AssignedToEmployeeId == id, cancellationToken))
            throw new ConflictException("Cannot delete this employee: they still have assigned tasks.");

        unitOfWork.Employees.Remove(employee);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureDepartmentAndManagerExistAsync(long departmentId, long? managerId, CancellationToken cancellationToken)
    {
        if (await unitOfWork.Departments.GetByIdAsync(departmentId, cancellationToken) is null)
            throw new NotFoundException(nameof(Department), departmentId);

        if (managerId is not null && await unitOfWork.Employees.GetByIdAsync(managerId.Value, cancellationToken) is null)
            throw new NotFoundException(nameof(Employee), managerId.Value);
    }

    private async Task<string> GenerateEmployeeCodeAsync(CancellationToken cancellationToken)
    {
        var count = (await unitOfWork.Employees.ListAsync(cancellationToken: cancellationToken)).Count;
        return $"EMP{count + 1:D4}";
    }

    private static EmployeeListItemDto ToListItemDto(Employee e) => new(
        e.Id, e.EmployeeCode, $"{e.User.FirstName} {e.User.LastName}", e.User.Email, e.JobTitle, e.Department.Name, e.EmploymentStatus);

    private static EmployeeDto ToDto(Employee e) => new(
        e.Id, e.EmployeeCode, $"{e.User.FirstName} {e.User.LastName}", e.User.Email, e.JobTitle,
        e.DepartmentId, e.Department.Name, e.EmploymentType, e.WorkMode, e.HireDate, e.TerminationDate, e.EmploymentStatus,
        e.ManagerId, e.Manager is null ? null : $"{e.Manager.User.FirstName} {e.Manager.User.LastName}",
        e.CountryId, e.TimeZoneId, e.WorkEmail, e.BaseSalary, e.SalaryCurrency);
}
