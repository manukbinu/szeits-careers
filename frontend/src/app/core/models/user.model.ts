export type ResumeParseStatus = 'NotUploaded' | 'Pending' | 'Parsed' | 'Failed' | 'ManuallyReviewed';

export interface CurrentUser {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
  profilePictureUrl: string | null;
  roles: string[];
  permissions: string[];
  /** Null for non-candidates. Drives candidateOnboardingCompleteGuard. */
  resumeParseStatus: ResumeParseStatus | null;
  /** Null for non-employees. Lets the Employee-role "My Performance" screen call
   * GET /reports/employee-performance/{employeeId} for its own report. */
  employeeId: number | null;
}
