using Szeits.Domain.Entities;

namespace Szeits.Application.Common.Interfaces;

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IRepository<Role> Roles { get; }
    IRepository<Permission> Permissions { get; }
    IRepository<UserRole> UserRoles { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    IRepository<Candidate> Candidates { get; }
    IRepository<Employee> Employees { get; }
    IRepository<Department> Departments { get; }
    IRepository<Vacancy> Vacancies { get; }
    IRepository<JobApplication> Applications { get; }
    IRepository<Interview> Interviews { get; }
    IRepository<TaskItem> Tasks { get; }
    IRepository<Deliverable> Deliverables { get; }
    IRepository<Notification> Notifications { get; }
    IRepository<Skill> Skills { get; }
    IRepository<Country> Countries { get; }
    IRepository<TimeZoneOption> TimeZones { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
