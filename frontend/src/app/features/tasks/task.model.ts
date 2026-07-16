import { DeliverableStatus, TaskItemStatus, TaskPriority } from '../../core/models/enums';

export interface TaskComment {
  id: number;
  authorUserId: number;
  authorUserName: string;
  commentText: string;
  createdAt: string;
}

export interface TaskDeliverable {
  id: number;
  submittedByEmployeeId: number;
  submittedByEmployeeName: string;
  fileName: string;
  contentType: string;
  sizeBytes: number;
  description: string | null;
  version: number;
  status: DeliverableStatus;
  reviewedByUserId: number | null;
  reviewedByUserName: string | null;
  reviewedAt: string | null;
  reviewNotes: string | null;
  createdAt: string;
}

export interface Task {
  id: number;
  title: string;
  description: string;
  expectedOutput: string | null;
  projectId: number | null;
  projectName: string | null;
  assignedToEmployeeId: number;
  assignedToEmployeeName: string;
  assignedByUserId: number;
  assignedByUserName: string;
  priority: TaskPriority;
  status: TaskItemStatus;
  progressPercentage: number;
  startDate: string | null;
  dueDate: string | null;
  estimatedHours: number | null;
  actualHours: number | null;
  completedAt: string | null;
  comments: TaskComment[];
  deliverables: TaskDeliverable[];
}

export interface TaskListItem {
  id: number;
  title: string;
  projectId: number | null;
  projectName: string | null;
  assignedToEmployeeId: number;
  assignedToEmployeeName: string;
  priority: TaskPriority;
  status: TaskItemStatus;
  progressPercentage: number;
  dueDate: string | null;
}

export interface CreateTaskRequest {
  title: string;
  description: string;
  expectedOutput?: string | null;
  projectId?: number | null;
  assignedToEmployeeId: number;
  priority: TaskPriority;
  startDate?: string | null;
  dueDate?: string | null;
  estimatedHours?: number | null;
}

export interface UpdateTaskRequest {
  title: string;
  description: string;
  expectedOutput?: string | null;
  projectId?: number | null;
  assignedToEmployeeId: number;
  priority: TaskPriority;
  startDate?: string | null;
  dueDate?: string | null;
  estimatedHours?: number | null;
  actualHours?: number | null;
}

export interface UpdateTaskStatusRequest {
  newStatus: TaskItemStatus;
}

export interface UpdateTaskProgressRequest {
  progressPercentage: number;
}

export interface CreateTaskCommentRequest {
  commentText: string;
}

export interface BoardFilter {
  projectId?: number | null;
  status?: TaskItemStatus | null;
  assignedToEmployeeId?: number | null;
}
