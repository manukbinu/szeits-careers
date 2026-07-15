/** Mirrors Szeits.Domain.Constants.RoleNames on the backend — keep in sync. */
export const RoleNames = {
  SuperAdmin: 'SuperAdmin',
  HR: 'HR',
  Admin: 'Admin',
  Employee: 'Employee',
  Candidate: 'Candidate',
} as const;

const DASHBOARD_ROUTE_BY_ROLE: Record<string, string> = {
  [RoleNames.SuperAdmin]: '/super-admin',
  [RoleNames.HR]: '/hr',
  [RoleNames.Admin]: '/admin',
  [RoleNames.Employee]: '/employee',
  [RoleNames.Candidate]: '/candidate',
};

/** First matching role wins — a user only ever holds one of these five roles in practice. */
export function getDashboardRouteForRoles(roles: string[]): string {
  for (const role of roles) {
    const route = DASHBOARD_ROUTE_BY_ROLE[role];
    if (route) return route;
  }
  return '/forbidden';
}
