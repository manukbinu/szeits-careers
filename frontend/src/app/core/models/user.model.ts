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
}
