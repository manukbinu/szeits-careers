import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

const BASE_URL = '/api/v1/dashboard';

export interface EmployeeDashboardStats {
  activeTasks: number;
  completedTasks: number;
  upcomingDeadlines: number;
  productivityScore: number;
}

export interface StaffDashboardStats {
  activeTasks: number;
  completedTasks: number;
}

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private readonly http = inject(HttpClient);

  getMyStats(): Observable<EmployeeDashboardStats> {
    return this.http.get<EmployeeDashboardStats>(`${BASE_URL}/me`);
  }

  getStaffStats(): Observable<StaffDashboardStats> {
    return this.http.get<StaffDashboardStats>(`${BASE_URL}/staff`);
  }
}
