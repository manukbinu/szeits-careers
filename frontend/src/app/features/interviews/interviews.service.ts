import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateInterviewRequest, Interview, RecordInterviewFeedbackRequest } from './interview.model';

const BASE_URL = '/api/v1/interviews';

@Injectable({ providedIn: 'root' })
export class InterviewsService {
  private readonly http = inject(HttpClient);

  schedule(request: CreateInterviewRequest): Observable<Interview> {
    return this.http.post<Interview>(BASE_URL, request);
  }

  recordFeedback(id: number, request: RecordInterviewFeedbackRequest): Observable<Interview> {
    return this.http.put<Interview>(`${BASE_URL}/${id}/feedback`, request);
  }

  cancel(id: number, reason?: string | null): Observable<void> {
    return this.http.put<void>(`${BASE_URL}/${id}/cancel`, { reason });
  }

  getForApplication(jobApplicationId: number): Observable<Interview[]> {
    return this.http.get<Interview[]>(BASE_URL, { params: { jobApplicationId } });
  }

  getMine(): Observable<Interview[]> {
    return this.http.get<Interview[]>(`${BASE_URL}/mine`);
  }
}
