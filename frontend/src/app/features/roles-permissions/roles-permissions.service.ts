import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

const BASE_URL = '/api/v1/roles-permissions';

export interface RoleSummary {
  id: number;
  name: string;
}

export interface PermissionRow {
  code: string;
  description: string | null;
  module: string | null;
  grantedToRoleNames: string[];
}

export interface RolesPermissionsMatrix {
  roles: RoleSummary[];
  permissions: PermissionRow[];
}

@Injectable({ providedIn: 'root' })
export class RolesPermissionsService {
  private readonly http = inject(HttpClient);

  getMatrix(): Observable<RolesPermissionsMatrix> {
    return this.http.get<RolesPermissionsMatrix>(BASE_URL);
  }
}
