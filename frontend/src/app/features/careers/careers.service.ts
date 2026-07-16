import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult } from '../../core/models/paged-result.model';
import { PublicDepartment, PublicVacancyDetail, PublicVacancyFilter, PublicVacancyListItem } from './careers.model';

const BASE_URL = '/api/v1/careers';

@Injectable({ providedIn: 'root' })
export class CareersService {
  private readonly http = inject(HttpClient);

  getVacancies(filter: PublicVacancyFilter, page = 1, pageSize = 20): Observable<PagedResult<PublicVacancyListItem>> {
    return this.http.get<PagedResult<PublicVacancyListItem>>(`${BASE_URL}/vacancies`, {
      params: { ...cleanParams(filter), page, pageSize },
    });
  }

  getVacancyBySlug(slug: string): Observable<PublicVacancyDetail> {
    return this.http.get<PublicVacancyDetail>(`${BASE_URL}/vacancies/${slug}`);
  }

  getDepartments(): Observable<PublicDepartment[]> {
    return this.http.get<PublicDepartment[]>(`${BASE_URL}/departments`);
  }
}

function cleanParams(filter: object): Record<string, string | number> {
  const result: Record<string, string | number> = {};
  for (const [key, value] of Object.entries(filter)) {
    if (value !== undefined && value !== null && value !== '') result[key] = value as string | number;
  }
  return result;
}
