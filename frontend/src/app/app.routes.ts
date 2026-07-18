import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { candidateOnboardingCompleteGuard } from './core/auth/candidate-onboarding-complete.guard';
import { RoleNames } from './core/auth/role-names';
import { roleGuard } from './core/auth/role.guard';
import { rootRedirectGuard } from './core/auth/root-redirect.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', canActivate: [rootRedirectGuard], children: [] },

  {
    path: 'careers',
    loadComponent: () => import('./layout/public-layout/public-layout.component').then((m) => m.PublicLayoutComponent),
    children: [
      { path: '', pathMatch: 'full', loadComponent: () => import('./features/careers/vacancy-list/vacancy-list.component').then((m) => m.VacancyListComponent) },
      { path: ':slug', loadComponent: () => import('./features/careers/vacancy-detail/vacancy-detail.component').then((m) => m.VacancyDetailComponent) },
    ],
  },

  {
    path: 'auth',
    loadComponent: () => import('./layout/auth-layout/auth-layout.component').then((m) => m.AuthLayoutComponent),
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'login' },
      { path: 'login', loadComponent: () => import('./features/auth/login/login.component').then((m) => m.LoginComponent) },
      { path: 'register', loadComponent: () => import('./features/auth/register/register.component').then((m) => m.RegisterComponent) },
      {
        path: 'forgot-password',
        loadComponent: () => import('./features/auth/forgot-password/forgot-password.component').then((m) => m.ForgotPasswordComponent),
      },
      {
        path: 'reset-password',
        loadComponent: () => import('./features/auth/reset-password/reset-password.component').then((m) => m.ResetPasswordComponent),
      },
      {
        path: 'verify-email',
        loadComponent: () => import('./features/auth/verify-email/verify-email.component').then((m) => m.VerifyEmailComponent),
      },
    ],
  },

  {
    path: 'super-admin',
    canActivate: [authGuard, roleGuard([RoleNames.SuperAdmin])],
    loadComponent: () => import('./layout/authenticated-shell/authenticated-shell.component').then((m) => m.AuthenticatedShellComponent),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./features/dashboard/super-admin/super-admin-dashboard.component').then((m) => m.SuperAdminDashboardComponent),
      },
      {
        path: 'account',
        loadComponent: () => import('./features/account/account.component').then((m) => m.AccountComponent),
      },
      {
        path: 'accounts',
        loadComponent: () =>
          import('./features/accounts/create-staff-account/create-staff-account.component').then((m) => m.CreateStaffAccountComponent),
      },
      {
        path: 'roles-permissions',
        loadComponent: () =>
          import('./features/roles-permissions/roles-permissions-list/roles-permissions-list.component').then((m) => m.RolesPermissionsListComponent),
      },
      {
        path: 'audit-log',
        loadComponent: () => import('./features/audit-logs/audit-log-list/audit-log-list.component').then((m) => m.AuditLogListComponent),
      },
      {
        path: 'departments',
        loadComponent: () => import('./features/departments/department-list/department-list.component').then((m) => m.DepartmentListComponent),
      },
      {
        path: 'vacancies',
        loadComponent: () => import('./features/vacancies/vacancy-list/vacancy-list.component').then((m) => m.VacancyListComponent),
      },
      {
        path: 'vacancies/new',
        loadComponent: () => import('./features/vacancies/vacancy-form/vacancy-form.component').then((m) => m.VacancyFormComponent),
      },
      {
        path: 'vacancies/:id',
        loadComponent: () => import('./features/vacancies/vacancy-detail/vacancy-detail.component').then((m) => m.VacancyDetailComponent),
      },
      {
        path: 'vacancies/:id/edit',
        loadComponent: () => import('./features/vacancies/vacancy-form/vacancy-form.component').then((m) => m.VacancyFormComponent),
      },
      {
        path: 'candidates',
        loadComponent: () => import('./features/candidates/candidate-search/candidate-search.component').then((m) => m.CandidateSearchComponent),
      },
      {
        path: 'candidates/:id',
        loadComponent: () => import('./features/candidates/candidate-detail/candidate-detail.component').then((m) => m.CandidateDetailComponent),
      },
      {
        path: 'applications',
        loadComponent: () => import('./features/applications/pipeline-board/pipeline-board.component').then((m) => m.PipelineBoardComponent),
      },
      {
        path: 'applications/:id',
        loadComponent: () =>
          import('./features/applications/application-detail/application-detail.component').then((m) => m.ApplicationDetailComponent),
      },
      {
        path: 'employees',
        loadComponent: () => import('./features/employees/employee-list/employee-list.component').then((m) => m.EmployeeListComponent),
      },
      {
        path: 'employees/:id',
        loadComponent: () => import('./features/employees/employee-detail/employee-detail.component').then((m) => m.EmployeeDetailComponent),
      },
      {
        path: 'projects',
        loadComponent: () => import('./features/projects/project-list/project-list.component').then((m) => m.ProjectListComponent),
      },
      {
        path: 'tasks',
        loadComponent: () => import('./features/tasks/task-board/task-board.component').then((m) => m.TaskBoardComponent),
      },
      {
        path: 'tasks/:id',
        loadComponent: () => import('./features/tasks/task-detail/task-detail.component').then((m) => m.TaskDetailComponent),
      },
      {
        path: 'reports',
        loadComponent: () => import('./features/reports/dashboard-report/dashboard-report.component').then((m) => m.DashboardReportComponent),
      },
      {
        path: 'employees/:id/performance',
        loadComponent: () => import('./features/reports/employee-performance/employee-performance.component').then((m) => m.EmployeePerformanceComponent),
      },
    ],
  },
  {
    path: 'hr',
    canActivate: [authGuard, roleGuard([RoleNames.HR])],
    loadComponent: () => import('./layout/authenticated-shell/authenticated-shell.component').then((m) => m.AuthenticatedShellComponent),
    children: [
      { path: '', pathMatch: 'full', loadComponent: () => import('./features/dashboard/hr/hr-dashboard.component').then((m) => m.HrDashboardComponent) },
      {
        path: 'account',
        loadComponent: () => import('./features/account/account.component').then((m) => m.AccountComponent),
      },
      {
        path: 'departments',
        loadComponent: () => import('./features/departments/department-list/department-list.component').then((m) => m.DepartmentListComponent),
      },
      {
        path: 'vacancies',
        loadComponent: () => import('./features/vacancies/vacancy-list/vacancy-list.component').then((m) => m.VacancyListComponent),
      },
      {
        path: 'vacancies/new',
        loadComponent: () => import('./features/vacancies/vacancy-form/vacancy-form.component').then((m) => m.VacancyFormComponent),
      },
      {
        path: 'vacancies/:id',
        loadComponent: () => import('./features/vacancies/vacancy-detail/vacancy-detail.component').then((m) => m.VacancyDetailComponent),
      },
      {
        path: 'vacancies/:id/edit',
        loadComponent: () => import('./features/vacancies/vacancy-form/vacancy-form.component').then((m) => m.VacancyFormComponent),
      },
      {
        path: 'candidates',
        loadComponent: () => import('./features/candidates/candidate-search/candidate-search.component').then((m) => m.CandidateSearchComponent),
      },
      {
        path: 'candidates/:id',
        loadComponent: () => import('./features/candidates/candidate-detail/candidate-detail.component').then((m) => m.CandidateDetailComponent),
      },
      {
        path: 'applications',
        loadComponent: () => import('./features/applications/pipeline-board/pipeline-board.component').then((m) => m.PipelineBoardComponent),
      },
      {
        path: 'applications/:id',
        loadComponent: () =>
          import('./features/applications/application-detail/application-detail.component').then((m) => m.ApplicationDetailComponent),
      },
      {
        path: 'employees',
        loadComponent: () => import('./features/employees/employee-list/employee-list.component').then((m) => m.EmployeeListComponent),
      },
      {
        path: 'employees/:id',
        loadComponent: () => import('./features/employees/employee-detail/employee-detail.component').then((m) => m.EmployeeDetailComponent),
      },
      {
        path: 'projects',
        loadComponent: () => import('./features/projects/project-list/project-list.component').then((m) => m.ProjectListComponent),
      },
      {
        path: 'tasks',
        loadComponent: () => import('./features/tasks/task-board/task-board.component').then((m) => m.TaskBoardComponent),
      },
      {
        path: 'tasks/:id',
        loadComponent: () => import('./features/tasks/task-detail/task-detail.component').then((m) => m.TaskDetailComponent),
      },
      {
        path: 'reports',
        loadComponent: () => import('./features/reports/dashboard-report/dashboard-report.component').then((m) => m.DashboardReportComponent),
      },
      {
        path: 'employees/:id/performance',
        loadComponent: () => import('./features/reports/employee-performance/employee-performance.component').then((m) => m.EmployeePerformanceComponent),
      },
    ],
  },
  {
    path: 'admin',
    canActivate: [authGuard, roleGuard([RoleNames.Admin])],
    loadComponent: () => import('./layout/authenticated-shell/authenticated-shell.component').then((m) => m.AuthenticatedShellComponent),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./features/dashboard/admin/admin-dashboard.component').then((m) => m.AdminDashboardComponent),
      },
      {
        path: 'account',
        loadComponent: () => import('./features/account/account.component').then((m) => m.AccountComponent),
      },
      {
        path: 'departments',
        loadComponent: () => import('./features/departments/department-list/department-list.component').then((m) => m.DepartmentListComponent),
      },
      {
        path: 'vacancies',
        loadComponent: () => import('./features/vacancies/vacancy-list/vacancy-list.component').then((m) => m.VacancyListComponent),
      },
      {
        path: 'vacancies/new',
        loadComponent: () => import('./features/vacancies/vacancy-form/vacancy-form.component').then((m) => m.VacancyFormComponent),
      },
      {
        path: 'vacancies/:id',
        loadComponent: () => import('./features/vacancies/vacancy-detail/vacancy-detail.component').then((m) => m.VacancyDetailComponent),
      },
      {
        path: 'vacancies/:id/edit',
        loadComponent: () => import('./features/vacancies/vacancy-form/vacancy-form.component').then((m) => m.VacancyFormComponent),
      },
      {
        path: 'candidates',
        loadComponent: () => import('./features/candidates/candidate-search/candidate-search.component').then((m) => m.CandidateSearchComponent),
      },
      {
        path: 'candidates/:id',
        loadComponent: () => import('./features/candidates/candidate-detail/candidate-detail.component').then((m) => m.CandidateDetailComponent),
      },
      {
        path: 'applications',
        loadComponent: () => import('./features/applications/pipeline-board/pipeline-board.component').then((m) => m.PipelineBoardComponent),
      },
      {
        path: 'applications/:id',
        loadComponent: () =>
          import('./features/applications/application-detail/application-detail.component').then((m) => m.ApplicationDetailComponent),
      },
      {
        path: 'employees',
        loadComponent: () => import('./features/employees/employee-list/employee-list.component').then((m) => m.EmployeeListComponent),
      },
      {
        path: 'employees/:id',
        loadComponent: () => import('./features/employees/employee-detail/employee-detail.component').then((m) => m.EmployeeDetailComponent),
      },
      {
        path: 'projects',
        loadComponent: () => import('./features/projects/project-list/project-list.component').then((m) => m.ProjectListComponent),
      },
      {
        path: 'tasks',
        loadComponent: () => import('./features/tasks/task-board/task-board.component').then((m) => m.TaskBoardComponent),
      },
      {
        path: 'tasks/:id',
        loadComponent: () => import('./features/tasks/task-detail/task-detail.component').then((m) => m.TaskDetailComponent),
      },
      {
        path: 'reports',
        loadComponent: () => import('./features/reports/dashboard-report/dashboard-report.component').then((m) => m.DashboardReportComponent),
      },
      {
        path: 'employees/:id/performance',
        loadComponent: () => import('./features/reports/employee-performance/employee-performance.component').then((m) => m.EmployeePerformanceComponent),
      },
    ],
  },
  {
    path: 'employee',
    canActivate: [authGuard, roleGuard([RoleNames.Employee])],
    loadComponent: () => import('./layout/authenticated-shell/authenticated-shell.component').then((m) => m.AuthenticatedShellComponent),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./features/dashboard/employee/employee-dashboard.component').then((m) => m.EmployeeDashboardComponent),
      },
      {
        path: 'account',
        loadComponent: () => import('./features/account/account.component').then((m) => m.AccountComponent),
      },
      {
        path: 'tasks',
        loadComponent: () => import('./features/tasks/my-tasks-board/my-tasks-board.component').then((m) => m.MyTasksBoardComponent),
      },
      {
        path: 'tasks/:id',
        loadComponent: () => import('./features/tasks/task-detail/task-detail.component').then((m) => m.TaskDetailComponent),
      },
      {
        path: 'interviews',
        loadComponent: () => import('./features/interviews/my-interviews/my-interviews.component').then((m) => m.MyInterviewsComponent),
      },
      {
        path: 'performance',
        loadComponent: () => import('./features/reports/employee-performance/employee-performance.component').then((m) => m.EmployeePerformanceComponent),
      },
    ],
  },
  {
    // Full-screen wizard, deliberately NOT wrapped in authenticated-shell — kept as its own top-
    // level route (not a child of 'candidate') so it isn't itself gated by the completeness
    // guard below, which would create a redirect loop.
    path: 'candidate/onboarding',
    canActivate: [authGuard, roleGuard([RoleNames.Candidate])],
    loadComponent: () => import('./features/candidates/onboarding/onboarding-wizard.component').then((m) => m.OnboardingWizardComponent),
  },
  {
    path: 'candidate',
    canActivate: [authGuard, roleGuard([RoleNames.Candidate])],
    loadComponent: () => import('./layout/authenticated-shell/authenticated-shell.component').then((m) => m.AuthenticatedShellComponent),
    children: [
      {
        path: '',
        canActivate: [candidateOnboardingCompleteGuard],
        children: [
          {
            path: '',
            pathMatch: 'full',
            loadComponent: () => import('./features/dashboard/candidate/candidate-dashboard.component').then((m) => m.CandidateDashboardComponent),
          },
          {
            path: 'applications',
            loadComponent: () => import('./features/applications/my-applications/my-applications.component').then((m) => m.MyApplicationsComponent),
          },
          {
            path: 'profile',
            loadComponent: () => import('./features/candidates/my-profile/my-profile.component').then((m) => m.MyProfileComponent),
          },
          {
            path: 'account',
            loadComponent: () => import('./features/account/account.component').then((m) => m.AccountComponent),
          },
        ],
      },
    ],
  },

  { path: 'forbidden', loadComponent: () => import('./features/forbidden/forbidden.component').then((m) => m.ForbiddenComponent) },
  { path: '**', redirectTo: '' },
];
