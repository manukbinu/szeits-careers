import { ProjectStatus } from '../../core/models/enums';

export interface Project {
  id: number;
  name: string;
  description: string | null;
  departmentId: number | null;
  departmentName: string | null;
  ownerEmployeeId: number | null;
  ownerEmployeeName: string | null;
  status: ProjectStatus;
  startDate: string | null;
  endDate: string | null;
}

export interface ProjectListItem {
  id: number;
  name: string;
  departmentName: string | null;
  ownerEmployeeName: string | null;
  status: ProjectStatus;
}

export interface CreateProjectRequest {
  name: string;
  description: string | null;
  departmentId?: number | null;
  ownerEmployeeId?: number | null;
  startDate?: string | null;
  endDate?: string | null;
}

export interface UpdateProjectRequest {
  name: string;
  description: string | null;
  departmentId?: number | null;
  ownerEmployeeId?: number | null;
  status: ProjectStatus;
  startDate?: string | null;
  endDate?: string | null;
}
