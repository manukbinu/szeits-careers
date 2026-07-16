import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { DeliverableStatus } from '../../core/models/enums';
import { TaskDeliverable } from './task.model';

const TASKS_BASE_URL = '/api/v1/tasks';
const DELIVERABLES_BASE_URL = '/api/v1/deliverables';

export interface ReviewDeliverableRequest {
  newStatus: DeliverableStatus;
  reviewNotes?: string | null;
}

@Injectable({ providedIn: 'root' })
export class DeliverablesService {
  private readonly http = inject(HttpClient);

  submit(taskId: number, file: File, description?: string | null): Observable<TaskDeliverable> {
    const formData = new FormData();
    formData.append('file', file);
    if (description) formData.append('description', description);
    return this.http.post<TaskDeliverable>(`${TASKS_BASE_URL}/${taskId}/deliverables`, formData);
  }

  getForTask(taskId: number): Observable<TaskDeliverable[]> {
    return this.http.get<TaskDeliverable[]>(`${TASKS_BASE_URL}/${taskId}/deliverables`);
  }

  review(id: number, request: ReviewDeliverableRequest): Observable<TaskDeliverable> {
    return this.http.put<TaskDeliverable>(`${DELIVERABLES_BASE_URL}/${id}/review`, request);
  }

  downloadUrl(id: number): string {
    return `${DELIVERABLES_BASE_URL}/${id}/download`;
  }
}
