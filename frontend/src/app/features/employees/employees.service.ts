import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { ConvertToEmployeeRequest, DirectAddEmployeeRequest, Employee, EmployeeListItem } from './employee.model';

const BASE_URL = '/api/v1/employees';

@Injectable({ providedIn: 'root' })
export class EmployeesService {
  private readonly http = inject(HttpClient);

  getAll(): Observable<EmployeeListItem[]> {
    return this.http.get<EmployeeListItem[]>(BASE_URL);
  }

  directAdd(request: DirectAddEmployeeRequest): Observable<Employee> {
    return this.http.post<Employee>(`${BASE_URL}/direct-add`, request);
  }

  convertCandidateToEmployee(candidateId: number, request: ConvertToEmployeeRequest): Observable<Employee> {
    return this.http.post<Employee>(`/api/v1/candidates/${candidateId}/convert-to-employee`, request);
  }
}
