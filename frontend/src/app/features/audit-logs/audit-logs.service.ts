import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

const BASE_URL = '/api/v1/audit-logs';

export interface AuditLog {
  id: number;
  createdAt: string;
  actorName: string | null;
  actorEmail: string | null;
  action: string;
  entityName: string;
  entityId: number;
  oldValues: string | null;
  newValues: string | null;
  ipAddress: string | null;
}

export interface PagedResult<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

@Injectable({ providedIn: 'root' })
export class AuditLogsService {
  private readonly http = inject(HttpClient);

  getRecent(pageSize = 50): Observable<PagedResult<AuditLog>> {
    return this.http.get<PagedResult<AuditLog>>(BASE_URL, { params: { pageNumber: 1, pageSize } });
  }
}
