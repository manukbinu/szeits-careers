import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult } from '../../core/models/paged-result.model';
import { CandidateListItem, CandidateProfile, CandidateSearchFilter, UpdateCandidateProfileRequest } from './candidate.model';

const BASE_URL = '/api/v1/candidates';

@Injectable({ providedIn: 'root' })
export class CandidatesService {
  private readonly http = inject(HttpClient);

  getMyProfile(): Observable<CandidateProfile> {
    return this.http.get<CandidateProfile>(`${BASE_URL}/me/profile`);
  }

  updateMyProfile(request: UpdateCandidateProfileRequest): Observable<CandidateProfile> {
    return this.http.put<CandidateProfile>(`${BASE_URL}/me/profile`, request);
  }

  uploadMyResume(file: File): Observable<CandidateProfile> {
    const formData = new FormData();
    formData.append('file', file);
    return this.http.post<CandidateProfile>(`${BASE_URL}/me/resume`, formData);
  }

  myResumeDownloadUrl(): string {
    return `${BASE_URL}/me/resume`;
  }

  search(filter: CandidateSearchFilter, page = 1, pageSize = 20): Observable<PagedResult<CandidateListItem>> {
    const params: Record<string, string | number | number[]> = { page, pageSize };
    if (filter.countryId) params['countryId'] = filter.countryId;
    if (filter.skillIds?.length) params['skillIds'] = filter.skillIds;
    if (filter.minYearsExperience) params['minYearsExperience'] = filter.minYearsExperience;
    if (filter.maxYearsExperience) params['maxYearsExperience'] = filter.maxYearsExperience;
    if (filter.educationText) params['educationText'] = filter.educationText;
    if (filter.maxNoticePeriodDays) params['maxNoticePeriodDays'] = filter.maxNoticePeriodDays;
    if (filter.locationText) params['locationText'] = filter.locationText;
    if (filter.search) params['search'] = filter.search;
    return this.http.get<PagedResult<CandidateListItem>>(BASE_URL, { params });
  }

  getById(id: number): Observable<CandidateProfile> {
    return this.http.get<CandidateProfile>(`${BASE_URL}/${id}`);
  }

  update(id: number, request: UpdateCandidateProfileRequest): Observable<CandidateProfile> {
    return this.http.put<CandidateProfile>(`${BASE_URL}/${id}`, request);
  }

  resumeDownloadUrl(id: number): string {
    return `${BASE_URL}/${id}/resume`;
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL}/${id}`);
  }
}
