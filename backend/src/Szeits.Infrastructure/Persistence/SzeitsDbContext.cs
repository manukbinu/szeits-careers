using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Szeits.Domain.Common;
using Szeits.Domain.Entities;

namespace Szeits.Infrastructure.Persistence;

public class SzeitsDbContext(DbContextOptions<SzeitsDbContext> options) : DbContext(options)
{
    // Identity & RBAC
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    // Reference / lookup
    public DbSet<Country> Countries => Set<Country>();
    public DbSet<TimeZoneOption> TimeZones => Set<TimeZoneOption>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Skill> Skills => Set<Skill>();

    // Recruitment / ATS
    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<CandidateSkill> CandidateSkills => Set<CandidateSkill>();
    public DbSet<Education> Education => Set<Education>();
    public DbSet<CandidateExperience> CandidateExperiences => Set<CandidateExperience>();
    public DbSet<Certification> Certifications => Set<Certification>();
    public DbSet<CandidateLanguage> CandidateLanguages => Set<CandidateLanguage>();
    public DbSet<CandidateProject> CandidateProjects => Set<CandidateProject>();
    public DbSet<Vacancy> Vacancies => Set<Vacancy>();
    public DbSet<VacancyRequiredSkill> VacancyRequiredSkills => Set<VacancyRequiredSkill>();
    public DbSet<JobApplication> Applications => Set<JobApplication>();
    public DbSet<ApplicationStatusHistory> ApplicationStatusHistory => Set<ApplicationStatusHistory>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<InterviewPanelist> InterviewPanelists => Set<InterviewPanelist>();

    // EMS / Task Management
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TaskComment> TaskComments => Set<TaskComment>();
    public DbSet<Deliverable> Deliverables => Set<Deliverable>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SzeitsDbContext).Assembly);

        // Global soft-delete query filter, applied uniformly to all 30 BaseEntity-derived types
        // so a plain Remove() (turned into a soft delete by the audit interceptor) is invisible
        // to every query without every LINQ query needing its own !IsDeleted clause.
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType)) continue;

            var parameter = Expression.Parameter(entityType.ClrType, "e");
            var isDeletedProperty = Expression.Property(parameter, nameof(BaseEntity.IsDeleted));
            var notDeleted = Expression.Not(isDeletedProperty);
            var lambda = Expression.Lambda(notDeleted, parameter);

            modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
        }
    }
}
