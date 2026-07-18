namespace Szeits.Domain.Constants;

/// <summary>Single source of truth for every permission code. The Phase 0 seeder reflects over
/// this class's public const string fields to populate the Permissions table, so code and DB
/// can never drift. Used as ASP.NET Core policy names via PermissionPolicyProvider — see
/// Szeits.WebApi/Authorization.</summary>
public static class PermissionCodes
{
    public const string VacanciesView = "vacancies.view";
    public const string VacanciesCreate = "vacancies.create";
    public const string VacanciesEdit = "vacancies.edit";
    public const string VacanciesPublish = "vacancies.publish";
    public const string VacanciesClose = "vacancies.close";
    public const string VacanciesArchive = "vacancies.archive";
    public const string VacanciesDelete = "vacancies.delete";

    public const string CandidatesView = "candidates.view";
    public const string CandidatesEdit = "candidates.edit";
    public const string CandidatesDelete = "candidates.delete";

    public const string ApplicationsReview = "applications.review";
    public const string ApplicationsApprove = "applications.approve";
    public const string ApplicationsReject = "applications.reject";
    public const string ApplicationsConvertToEmployee = "applications.convertToEmployee";
    public const string ApplicationsShortlist = "applications.shortlist";
    public const string ApplicationsCreateOwn = "applications.createOwn";
    public const string ApplicationsViewOwn = "applications.viewOwn";
    public const string ApplicationsWithdrawOwn = "applications.withdrawOwn";

    public const string InterviewsSchedule = "interviews.schedule";
    public const string InterviewsRecordFeedback = "interviews.recordFeedback";
    public const string InterviewsCancel = "interviews.cancel";
    public const string InterviewsViewOwn = "interviews.viewOwn";

    public const string EmployeesView = "employees.view";
    public const string EmployeesCreate = "employees.create";
    public const string EmployeesEdit = "employees.edit";
    public const string EmployeesTerminate = "employees.terminate";
    public const string EmployeesDelete = "employees.delete";

    public const string DepartmentsManage = "departments.manage";

    public const string ProfileViewOwn = "profile.viewOwn";
    public const string ProfileEditOwn = "profile.editOwn";

    public const string TasksViewAll = "tasks.viewAll";
    public const string TasksCreate = "tasks.create";
    public const string TasksAssign = "tasks.assign";
    public const string TasksEdit = "tasks.edit";
    public const string TasksDelete = "tasks.delete";
    public const string TasksViewOwn = "tasks.viewOwn";
    public const string TasksUpdateOwnStatus = "tasks.updateOwnStatus";
    public const string TasksComment = "tasks.comment";

    public const string DeliverablesSubmit = "deliverables.submit";
    public const string DeliverablesReview = "deliverables.review";

    public const string ReportsViewDashboard = "reports.viewDashboard";
    public const string ReportsViewAllPerformance = "reports.viewAllPerformance";
    public const string ReportsExport = "reports.export";
    public const string ReportsViewOwnPerformance = "reports.viewOwnPerformance";

    public const string AccountsCreateStaff = "accounts.createStaff";

    public const string RolesManage = "roles.manage";
    public const string PermissionsManage = "permissions.manage";
    public const string AuditLogsView = "auditlogs.view";
}
