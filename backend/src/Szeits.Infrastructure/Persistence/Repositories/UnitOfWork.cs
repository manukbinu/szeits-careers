using Szeits.Application.Common.Interfaces;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence.Repositories;

public class UnitOfWork(SzeitsDbContext context) : IUnitOfWork
{
    public IUserRepository Users { get; } = new UserRepository(context);
    public IRepository<Role> Roles { get; } = new Repository<Role>(context);
    public IRepository<Permission> Permissions { get; } = new Repository<Permission>(context);
    public IRepository<UserRole> UserRoles { get; } = new Repository<UserRole>(context);
    public IRefreshTokenRepository RefreshTokens { get; } = new RefreshTokenRepository(context);
    public IRepository<Candidate> Candidates { get; } = new Repository<Candidate>(context);
    public IRepository<Employee> Employees { get; } = new Repository<Employee>(context);
    public IRepository<Department> Departments { get; } = new Repository<Department>(context);
    public IRepository<Vacancy> Vacancies { get; } = new Repository<Vacancy>(context);
    public IRepository<JobApplication> Applications { get; } = new Repository<JobApplication>(context);
    public IRepository<Interview> Interviews { get; } = new Repository<Interview>(context);
    public IRepository<TaskItem> Tasks { get; } = new Repository<TaskItem>(context);
    public IRepository<Deliverable> Deliverables { get; } = new Repository<Deliverable>(context);
    public IRepository<Notification> Notifications { get; } = new Repository<Notification>(context);
    public IRepository<Skill> Skills { get; } = new Repository<Skill>(context);
    public IRepository<Country> Countries { get; } = new Repository<Country>(context);
    public IRepository<TimeZoneOption> TimeZones { get; } = new Repository<TimeZoneOption>(context);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        context.SaveChangesAsync(cancellationToken);
}
