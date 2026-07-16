using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IRepository<Role> Roles { get; }
    IPermissionRepository Permissions { get; }
    IRepository<UserRole> UserRoles { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    ICandidateRepository Candidates { get; }
    IEmployeeRepository Employees { get; }
    IDepartmentRepository Departments { get; }
    IVacancyRepository Vacancies { get; }
    IJobApplicationRepository Applications { get; }
    IInterviewRepository Interviews { get; }
    IProjectRepository Projects { get; }
    ITaskItemRepository Tasks { get; }
    IRepository<TaskComment> TaskComments { get; }
    IDeliverableRepository Deliverables { get; }
    IRepository<Notification> Notifications { get; }
    IRepository<Skill> Skills { get; }
    IRepository<Country> Countries { get; }
    IRepository<TimeZoneOption> TimeZones { get; }
    IAuditLogRepository AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
