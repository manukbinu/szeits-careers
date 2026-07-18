import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  ConvertToEmployeeRequest,
  DirectAddEmployeeRequest,
  Employee,
  EmployeeListItem,
  TerminateEmployeeRequest,
  UpdateEmployeeRequest,
} from './employee.model';

const BASE_URL = '/api/v1/employees';

@Injectable({ providedIn: 'root' })
export class EmployeesService {
  private readonly http = inject(HttpClient);

  getAll(): Observable<EmployeeListItem[]> {
    return this.http.get<EmployeeListItem[]>(BASE_URL);
  }

  getById(id: number): Observable<Employee> {
    return this.http.get<Employee>(`${BASE_URL}/${id}`);
  }

  directAdd(request: DirectAddEmployeeRequest): Observable<Employee> {
    return this.http.post<Employee>(`${BASE_URL}/direct-add`, request);
  }

  convertCandidateToEmployee(candidateId: number, request: ConvertToEmployeeRequest): Observable<Employee> {
    return this.http.post<Employee>(`/api/v1/candidates/${candidateId}/convert-to-employee`, request);
  }

  update(id: number, request: UpdateEmployeeRequest): Observable<Employee> {
    return this.http.put<Employee>(`${BASE_URL}/${id}`, request);
  }

  terminate(id: number, request: TerminateEmployeeRequest): Observable<Employee> {
    return this.http.put<Employee>(`${BASE_URL}/${id}/terminate`, request);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL}/${id}`);
  }
}
