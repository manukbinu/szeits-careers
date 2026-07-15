import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateStaffAccountRequest, StaffAccount } from './staff-account.model';

const BASE_URL = '/api/v1/admin/accounts';

@Injectable({ providedIn: 'root' })
export class AccountsService {
  private readonly http = inject(HttpClient);

  create(request: CreateStaffAccountRequest): Observable<StaffAccount> {
    return this.http.post<StaffAccount>(BASE_URL, request);
  }

  getAll(): Observable<StaffAccount[]> {
    return this.http.get<StaffAccount[]>(BASE_URL);
  }

  deactivate(id: number): Observable<void> {
    return this.http.put<void>(`${BASE_URL}/${id}/deactivate`, {});
  }

  reactivate(id: number): Observable<void> {
    return this.http.put<void>(`${BASE_URL}/${id}/reactivate`, {});
  }
}
