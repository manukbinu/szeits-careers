import { ApplicationStatus } from '../../core/models/enums';

export interface ApplicationStatusHistoryEntry {
  fromStatus: ApplicationStatus | null;
  toStatus: ApplicationStatus;
  changedByName: string;
  changedAt: string;
  notes: string | null;
}

export interface Application {
  id: number;
  vacancyId: number;
  vacancyTitle: string;
  candidateId: number;
  candidateName: string;
  status: ApplicationStatus;
  appliedAt: string;
  coverLetter: string | null;
  rejectionReason: string | null;
  statusHistory: ApplicationStatusHistoryEntry[];
}

export interface ApplicationListItem {
  id: number;
  vacancyId: number;
  vacancyTitle: string;
  candidateId: number;
  candidateName: string;
  status: ApplicationStatus;
  appliedAt: string;
}

export interface CreateApplicationRequest {
  vacancySlug: string;
  coverLetter?: string | null;
}

export interface UpdateApplicationStatusRequest {
  newStatus: ApplicationStatus;
  notes?: string | null;
  rejectionReason?: string | null;
}
