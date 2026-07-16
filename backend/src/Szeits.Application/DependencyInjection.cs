using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Szeits.Application.Features.Accounts;
using Szeits.Application.Features.Auth;
using Szeits.Application.Features.Applications;
using Szeits.Application.Features.AuditLogs;
using Szeits.Application.Features.Candidates;
using Szeits.Application.Features.Dashboard;
using Szeits.Application.Features.Deliverables;
using Szeits.Application.Features.Departments;
using Szeits.Application.Features.Employees;
using Szeits.Application.Features.Interviews;
using Szeits.Application.Features.Notifications;
using Szeits.Application.Features.Projects;
using Szeits.Application.Features.Reports;
using Szeits.Application.Features.RolesPermissions;
using Szeits.Application.Features.Skills;
using Szeits.Application.Features.Tasks;
using Szeits.Application.Features.Vacancies;

namespace Szeits.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<ISkillService, SkillService>();
        services.AddScoped<IVacancyService, VacancyService>();
        services.AddScoped<ICandidateService, CandidateService>();
        services.AddScoped<IJobApplicationService, JobApplicationService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IInterviewService, InterviewService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IDeliverableService, DeliverableService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IRolesPermissionsService, RolesPermissionsService>();
        services.AddScoped<IAuditLogService, AuditLogService>();

        return services;
    }
}
