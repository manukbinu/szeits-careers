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

export type EmploymentStatus = 'Active' | 'OnLeave' | 'Terminated' | 'Resigned';
export type ProjectStatus = 'Planning' | 'Active' | 'OnHold' | 'Completed' | 'Cancelled';
export type RoundCategory = 'Screening' | 'Technical' | 'HR' | 'Final' | 'Other';
export type InterviewMode = 'Phone' | 'Video' | 'InPerson';
export type InterviewStatus = 'Scheduled' | 'Completed' | 'Cancelled' | 'Rescheduled' | 'NoShow';
export type InterviewOutcome = 'Pending' | 'Passed' | 'Failed';
export type NotificationType =
  | 'NewApplication'
  | 'CandidateApproval'
  | 'CandidateRejection'
  | 'Interview'
  | 'NewTaskAssignment'
  | 'DeadlineReminder'
  | 'TaskCompletion';

export type TaskItemStatus = 'NotStarted' | 'InProgress' | 'Blocked' | 'ReviewPending' | 'Completed' | 'Reopened';
export type TaskPriority = 'Low' | 'Medium' | 'High' | 'Urgent';
export type DeliverableStatus = 'Submitted' | 'Approved' | 'RevisionRequested';

export const VACANCY_STATUSES: VacancyStatus[] = ['Draft', 'Published', 'Closed', 'Archived'];
export const EMPLOYMENT_TYPES: EmploymentType[] = ['FullTime', 'PartTime', 'Contract', 'Internship', 'Freelance'];
export const WORK_MODES: WorkMode[] = ['Remote', 'Hybrid', 'OnSite'];
export const EMPLOYMENT_STATUSES: EmploymentStatus[] = ['Active', 'OnLeave', 'Terminated', 'Resigned'];
export const PROJECT_STATUSES: ProjectStatus[] = ['Planning', 'Active', 'OnHold', 'Completed', 'Cancelled'];
export const ROUND_CATEGORIES: RoundCategory[] = ['Screening', 'Technical', 'HR', 'Final', 'Other'];
export const INTERVIEW_MODES: InterviewMode[] = ['Phone', 'Video', 'InPerson'];
export const INTERVIEW_OUTCOMES: InterviewOutcome[] = ['Pending', 'Passed', 'Failed'];

export const TASK_STATUSES: TaskItemStatus[] = ['NotStarted', 'InProgress', 'Blocked', 'ReviewPending', 'Completed', 'Reopened'];
export const TASK_PRIORITIES: TaskPriority[] = ['Low', 'Medium', 'High', 'Urgent'];
export const DELIVERABLE_STATUSES: DeliverableStatus[] = ['Submitted', 'Approved', 'RevisionRequested'];

/** Mirrors backend Szeits.Domain.Constants.TaskStatusTransitions — used client-side to disable
 * drag targets that are guaranteed to 409, not as the source of truth (the server still
 * enforces this on every status update). */
export const TASK_STATUS_TRANSITIONS: Record<TaskItemStatus, TaskItemStatus[]> = {
  NotStarted: ['InProgress'],
  InProgress: ['Blocked', 'ReviewPending', 'Completed'],
  Blocked: ['InProgress'],
  ReviewPending: ['Completed', 'Reopened'],
  Completed: ['Reopened'],
  Reopened: ['InProgress'],
};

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
