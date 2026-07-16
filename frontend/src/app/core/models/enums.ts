/** Mirrors Szeits.Domain.Enums on the backend — keep in sync. */

export type VacancyStatus = 'Draft' | 'Published' | 'Closed' | 'Archived';
export type EmploymentType = 'FullTime' | 'PartTime' | 'Contract' | 'Internship' | 'Freelance';
export type WorkMode = 'Remote' | 'Hybrid' | 'OnSite';

export type ApplicationStatus =
  | 'Applied'
  | 'UnderReview'
  | 'Shortlisted'
  | 'InterviewScheduled'
  | 'TechnicalRound'
  | 'HRRound'
  | 'Selected'
  | 'OfferReleased'
  | 'Joined'
  | 'Rejected'
  | 'Withdrawn';

export const VACANCY_STATUSES: VacancyStatus[] = ['Draft', 'Published', 'Closed', 'Archived'];
export const EMPLOYMENT_TYPES: EmploymentType[] = ['FullTime', 'PartTime', 'Contract', 'Internship', 'Freelance'];
export const WORK_MODES: WorkMode[] = ['Remote', 'Hybrid', 'OnSite'];

export const APPLICATION_PIPELINE_STATUSES: ApplicationStatus[] = [
  'Applied',
  'UnderReview',
  'Shortlisted',
  'InterviewScheduled',
  'TechnicalRound',
  'HRRound',
  'Selected',
  'OfferReleased',
  'Joined',
];

/** Human-friendly label — splits PascalCase ("InterviewScheduled" -> "Interview Scheduled") and
 * acronym boundaries ("HRRound" -> "HR Round"). */
export function humanizeEnum(value: string): string {
  return value.replace(/([a-z])([A-Z])/g, '$1 $2').replace(/([A-Z]+)([A-Z][a-z])/g, '$1 $2');
}
