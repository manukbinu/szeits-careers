import { InterviewMode, InterviewOutcome, InterviewStatus, RoundCategory } from '../../core/models/enums';

export interface Interview {
  id: number;
  jobApplicationId: number;
  vacancyTitle: string;
  candidateName: string;
  round: number;
  roundCategory: RoundCategory;
  mode: InterviewMode;
  scheduledAtUtc: string;
  durationMinutes: number;
  locationOrMeetingLink: string | null;
  primaryInterviewerEmployeeId: number;
  interviewerName: string;
  status: InterviewStatus;
  feedback: string | null;
  rating: number | null;
  outcome: InterviewOutcome | null;
}

export interface CreateInterviewRequest {
  jobApplicationId: number;
  round: number;
  roundCategory: RoundCategory;
  mode: InterviewMode;
  scheduledAtUtc: string;
  durationMinutes: number;
  locationOrMeetingLink?: string | null;
  primaryInterviewerEmployeeId: number;
}

export interface RecordInterviewFeedbackRequest {
  feedback: string;
  rating: number;
  outcome: InterviewOutcome;
}
