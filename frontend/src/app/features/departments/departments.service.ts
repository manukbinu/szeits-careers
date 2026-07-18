import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateDepartmentRequest, Department, UpdateDepartmentRequest } from './department.model';

const BASE_URL = '/api/v1/departments';

@Injectable({ providedIn: 'root' })
export class DepartmentsService {
  private readonly http = inject(HttpClient);

  getAll(includeInactive = false): Observable<Department[]> {
    return this.http.get<Department[]>(BASE_URL, { params: { includeInactive } });
  }

  create(request: CreateDepartmentRequest): Observable<Department> {
    return this.http.post<Department>(BASE_URL, request);
  }

  update(id: number, request: UpdateDepartmentRequest): Observable<Department> {
    return this.http.put<Department>(`${BASE_URL}/${id}`, request);
  }

  deactivate(id: number): Observable<void> {
    return this.http.put<void>(`${BASE_URL}/${id}/deactivate`, {});
  }

  reactivate(id: number): Observable<void> {
    return this.http.put<void>(`${BASE_URL}/${id}/reactivate`, {});
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL}/${id}`);
  }
}
