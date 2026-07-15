import { Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';
import { RoleNames } from './core/auth/role-names';
import { roleGuard } from './core/auth/role.guard';
import { rootRedirectGuard } from './core/auth/root-redirect.guard';

export const routes: Routes = [
  { path: '', pathMatch: 'full', canActivate: [rootRedirectGuard], children: [] },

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
        path: 'accounts',
        loadComponent: () =>
          import('./features/accounts/create-staff-account/create-staff-account.component').then((m) => m.CreateStaffAccountComponent),
      },
    ],
  },
  {
    path: 'hr',
    canActivate: [authGuard, roleGuard([RoleNames.HR])],
    loadComponent: () => import('./layout/authenticated-shell/authenticated-shell.component').then((m) => m.AuthenticatedShellComponent),
    children: [
      { path: '', pathMatch: 'full', loadComponent: () => import('./features/dashboard/hr/hr-dashboard.component').then((m) => m.HrDashboardComponent) },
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
    ],
  },
  {
    path: 'candidate',
    canActivate: [authGuard, roleGuard([RoleNames.Candidate])],
    loadComponent: () => import('./layout/authenticated-shell/authenticated-shell.component').then((m) => m.AuthenticatedShellComponent),
    children: [
      {
        path: '',
        pathMatch: 'full',
        loadComponent: () => import('./features/dashboard/candidate/candidate-dashboard.component').then((m) => m.CandidateDashboardComponent),
      },
    ],
  },

  { path: 'forbidden', loadComponent: () => import('./features/forbidden/forbidden.component').then((m) => m.ForbiddenComponent) },
  { path: '**', redirectTo: '' },
];
