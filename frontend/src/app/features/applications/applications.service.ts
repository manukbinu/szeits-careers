import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult } from '../../core/models/paged-result.model';
import { Application, ApplicationListItem, UpdateApplicationStatusRequest } from './application.model';

const BASE_URL = '/api/v1/applications';

@Injectable({ providedIn: 'root' })
export class ApplicationsService {
  private readonly http = inject(HttpClient);

  applyBySlug(vacancySlug: string, coverLetter?: string | null): Observable<Application> {
    return this.http.post<Application>(BASE_URL, { vacancySlug, coverLetter });
  }

  getMyApplications(): Observable<ApplicationListItem[]> {
    return this.http.get<ApplicationListItem[]>(`${BASE_URL}/me`);
  }

  withdraw(id: number, reason?: string | null): Observable<void> {
    return this.http.put<void>(`${BASE_URL}/${id}/withdraw`, { reason });
  }

  getPipeline(vacancyId?: number, status?: string): Observable<PagedResult<ApplicationListItem>> {
    const params: Record<string, string | number> = {};
    if (vacancyId) params['vacancyId'] = vacancyId;
    if (status) params['status'] = status;
    return this.http.get<PagedResult<ApplicationListItem>>(BASE_URL, { params });
  }

  getById(id: number): Observable<Application> {
    return this.http.get<Application>(`${BASE_URL}/${id}`);
  }

  updateStatus(id: number, request: UpdateApplicationStatusRequest): Observable<Application> {
    return this.http.put<Application>(`${BASE_URL}/${id}/status`, request);
  }
}
