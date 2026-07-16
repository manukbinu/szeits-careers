using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class UnitOfWork(SzeitsDbContext context) : IUnitOfWork
{
    public IUserRepository Users { get; } = new UserRepository(context);
    public IRepository<Role> Roles { get; } = new Repository<Role>(context);
    public IPermissionRepository Permissions { get; } = new PermissionRepository(context);
    public IRepository<UserRole> UserRoles { get; } = new Repository<UserRole>(context);
    public IRefreshTokenRepository RefreshTokens { get; } = new RefreshTokenRepository(context);
    public ICandidateRepository Candidates { get; } = new CandidateRepository(context);
    public IEmployeeRepository Employees { get; } = new EmployeeRepository(context);
    public IDepartmentRepository Departments { get; } = new DepartmentRepository(context);
    public IVacancyRepository Vacancies { get; } = new VacancyRepository(context);
    public IJobApplicationRepository Applications { get; } = new JobApplicationRepository(context);
    public IInterviewRepository Interviews { get; } = new InterviewRepository(context);
    public IProjectRepository Projects { get; } = new ProjectRepository(context);
    public ITaskItemRepository Tasks { get; } = new TaskItemRepository(context);
    public IRepository<TaskComment> TaskComments { get; } = new Repository<TaskComment>(context);
    public IDeliverableRepository Deliverables { get; } = new DeliverableRepository(context);
    public IRepository<Notification> Notifications { get; } = new Repository<Notification>(context);
    public IRepository<Skill> Skills { get; } = new Repository<Skill>(context);
    public IRepository<Country> Countries { get; } = new Repository<Country>(context);
    public IRepository<TimeZoneOption> TimeZones { get; } = new Repository<TimeZoneOption>(context);
    public IAuditLogRepository AuditLogs { get; } = new AuditLogRepository(context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
