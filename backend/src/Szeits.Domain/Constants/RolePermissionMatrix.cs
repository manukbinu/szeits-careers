namespace Szeits.Domain.Constants;

/// <summary>Role -> granted permission codes, exactly matching the RBAC Design permission
/// matrix in the plan. The Phase 0 seeder reads this to populate RolePermissions. Encodes the
/// spec's exact HR &#8835; Admin delta: Admin lacks VacanciesArchive and ApplicationsShortlist;
/// everywhere else HR and Admin are equal ("Both HR and Admin users should have recruitment
/// and employee management permissions").</summary>
public static class RolePermissionMatrix
{
    private static readonly string[] SharedRecruitmentAndEmployeeManagement =
    [
        PermissionCodes.VacanciesView,
        PermissionCodes.VacanciesCreate,
        PermissionCodes.VacanciesEdit,
        PermissionCodes.VacanciesPublish,
        PermissionCodes.VacanciesClose,
        PermissionCodes.VacanciesDelete,
        PermissionCodes.CandidatesView,
        PermissionCodes.CandidatesEdit,
        PermissionCodes.CandidatesDelete,
        PermissionCodes.ApplicationsReview,
        PermissionCodes.ApplicationsApprove,
        PermissionCodes.ApplicationsReject,
        PermissionCodes.ApplicationsConvertToEmployee,
        PermissionCodes.InterviewsSchedule,
        PermissionCodes.InterviewsRecordFeedback,
        PermissionCodes.InterviewsCancel,
        PermissionCodes.EmployeesView,
        PermissionCodes.EmployeesCreate,
        PermissionCodes.EmployeesEdit,
        PermissionCodes.EmployeesTerminate,
        PermissionCodes.EmployeesDelete,
        PermissionCodes.DepartmentsManage,
        PermissionCodes.ProfileViewOwn,
        PermissionCodes.ProfileEditOwn,
        PermissionCodes.TasksViewAll,
        PermissionCodes.TasksCreate,
        PermissionCodes.TasksAssign,
        PermissionCodes.TasksEdit,
        PermissionCodes.TasksDelete,
        PermissionCodes.DeliverablesReview,
        PermissionCodes.ReportsViewDashboard,
        PermissionCodes.ReportsViewAllPerformance,
        PermissionCodes.ReportsExport,
    ];

    public static readonly IReadOnlyDictionary<string, IReadOnlyList<string>> ByRole = new Dictionary<string, IReadOnlyList<string>>
    {
        [RoleNames.SuperAdmin] =
        [
            .. SharedRecruitmentAndEmployeeManagement,
            PermissionCodes.VacanciesArchive,
            PermissionCodes.ApplicationsShortlist,
            PermissionCodes.AccountsCreateStaff,
            PermissionCodes.RolesManage,
            PermissionCodes.PermissionsManage,
            PermissionCodes.AuditLogsView,
        ],

        [RoleNames.HR] =
        [
            .. SharedRecruitmentAndEmployeeManagement,
            PermissionCodes.VacanciesArchive,
            PermissionCodes.ApplicationsShortlist,
        ],

        // Admin: everything HR has except VacanciesArchive and ApplicationsShortlist.
        [RoleNames.Admin] = SharedRecruitmentAndEmployeeManagement,

        [RoleNames.Employee] =
        [
            PermissionCodes.ProfileViewOwn,
            PermissionCodes.ProfileEditOwn,
            PermissionCodes.TasksViewOwn,
            PermissionCodes.TasksUpdateOwnStatus,
            PermissionCodes.TasksComment,
            PermissionCodes.DeliverablesSubmit,
            PermissionCodes.ReportsViewOwnPerformance,
            PermissionCodes.InterviewsSchedule, // as interviewer, own panel assignments only — ownership-checked in the service layer
            PermissionCodes.InterviewsRecordFeedback, // own assigned interviews only — ownership-checked in the service layer
        ],

        [RoleNames.Candidate] =
        [
            PermissionCodes.ProfileViewOwn,
            PermissionCodes.ProfileEditOwn,
            PermissionCodes.ApplicationsCreateOwn,
            PermissionCodes.ApplicationsViewOwn,
            PermissionCodes.ApplicationsWithdrawOwn,
            PermissionCodes.InterviewsViewOwn,
        ],
    };
}
