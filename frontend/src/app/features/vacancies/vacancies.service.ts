import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { PagedResult } from '../../core/models/paged-result.model';
import { Vacancy, VacancyFilter, VacancyFormRequest, VacancyListItem } from './vacancy.model';

const BASE_URL = '/api/v1/vacancies';

@Injectable({ providedIn: 'root' })
export class VacanciesService {
  private readonly http = inject(HttpClient);

  getAll(filter: VacancyFilter = {}, page = 1, pageSize = 20): Observable<PagedResult<VacancyListItem>> {
    const params: Record<string, string | number> = { page, pageSize };
    if (filter.departmentId) params['departmentId'] = filter.departmentId;
    if (filter.status) params['status'] = filter.status;
    if (filter.search) params['search'] = filter.search;
    return this.http.get<PagedResult<VacancyListItem>>(BASE_URL, { params });
  }

  getById(id: number): Observable<Vacancy> {
    return this.http.get<Vacancy>(`${BASE_URL}/${id}`);
  }

  create(request: VacancyFormRequest): Observable<Vacancy> {
    return this.http.post<Vacancy>(BASE_URL, request);
  }

  update(id: number, request: VacancyFormRequest): Observable<Vacancy> {
    return this.http.put<Vacancy>(`${BASE_URL}/${id}`, request);
  }

  publish(id: number): Observable<Vacancy> {
    return this.http.put<Vacancy>(`${BASE_URL}/${id}/publish`, {});
  }

  close(id: number): Observable<Vacancy> {
    return this.http.put<Vacancy>(`${BASE_URL}/${id}/close`, {});
  }

  archive(id: number): Observable<Vacancy> {
    return this.http.put<Vacancy>(`${BASE_URL}/${id}/archive`, {});
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL}/${id}`);
  }
}
