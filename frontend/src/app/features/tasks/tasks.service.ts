import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  BoardFilter,
  CreateTaskCommentRequest,
  CreateTaskRequest,
  Task,
  TaskComment,
  TaskListItem,
  UpdateTaskProgressRequest,
  UpdateTaskRequest,
  UpdateTaskStatusRequest,
} from './task.model';

const BASE_URL = '/api/v1/tasks';

@Injectable({ providedIn: 'root' })
export class TasksService {
  private readonly http = inject(HttpClient);

  getBoard(filter: BoardFilter = {}): Observable<TaskListItem[]> {
    const params: Record<string, string | number> = {};
    if (filter.projectId) params['projectId'] = filter.projectId;
    if (filter.status) params['status'] = filter.status;
    if (filter.assignedToEmployeeId) params['assignedToEmployeeId'] = filter.assignedToEmployeeId;
    return this.http.get<TaskListItem[]>(BASE_URL, { params });
  }

  getMyBoard(): Observable<TaskListItem[]> {
    return this.http.get<TaskListItem[]>(`${BASE_URL}/me`);
  }

  getById(id: number): Observable<Task> {
    return this.http.get<Task>(`${BASE_URL}/${id}`);
  }

  create(request: CreateTaskRequest): Observable<Task> {
    return this.http.post<Task>(BASE_URL, request);
  }

  update(id: number, request: UpdateTaskRequest): Observable<Task> {
    return this.http.put<Task>(`${BASE_URL}/${id}`, request);
  }

  updateStatus(id: number, request: UpdateTaskStatusRequest): Observable<Task> {
    return this.http.put<Task>(`${BASE_URL}/${id}/status`, request);
  }

  updateProgress(id: number, request: UpdateTaskProgressRequest): Observable<Task> {
    return this.http.put<Task>(`${BASE_URL}/${id}/progress`, request);
  }

  addComment(id: number, request: CreateTaskCommentRequest): Observable<TaskComment> {
    return this.http.post<TaskComment>(`${BASE_URL}/${id}/comments`, request);
  }

  getComments(id: number): Observable<TaskComment[]> {
    return this.http.get<TaskComment[]>(`${BASE_URL}/${id}/comments`);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL}/${id}`);
  }
}
