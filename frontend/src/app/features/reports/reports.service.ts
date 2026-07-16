import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

const BASE_URL = '/api/v1/reports';

export interface MonthlyCount {
  year: number;
  month: number;
  count: number;
}

export interface StatusCount {
  status: string;
  count: number;
}

export interface MonthlyTaskCompletion {
  year: number;
  month: number;
  completed: number;
  notCompleted: number;
}

export interface WeeklyTaskCount {
  weekStart: string;
  completed: number;
}

export interface MonthlyTaskCount {
  year: number;
  month: number;
  completed: number;
}

export interface DashboardReport {
  totalCandidates: number;
  totalEmployees: number;
  activeVacancies: number;
  totalApplications: number;
  pendingReviews: number;
  selectedCandidates: number;
  newEmployeesLast30Days: number;
  activeTasks: number;
  completedTasks: number;
  delayedTasks: number;
  applicationsPerMonth: MonthlyCount[];
  hiringFunnel: StatusCount[];
  taskCompletionTrend: MonthlyTaskCompletion[];
}

export interface EmployeePerformanceReport {
  employeeId: number;
  fullName: string;
  countryName: string | null;
  departmentName: string;
  jobTitle: string;
  assignedTasks: number;
  completedTasks: number;
  pendingTasks: number;
  delayedTasks: number;
  averageCompletionDays: number | null;
  productivityScore: number;
  weeklyCompletionTrend: WeeklyTaskCount[];
  monthlyCompletionTrend: MonthlyTaskCount[];
}

export type ReportExportType = 'Dashboard' | 'HiringFunnel' | 'TaskCompletion' | 'EmployeePerformance';
export type ReportExportFormat = 'Pdf' | 'Csv' | 'Xlsx';

const EXTENSION_BY_FORMAT: Record<ReportExportFormat, string> = { Pdf: 'pdf', Csv: 'csv', Xlsx: 'xlsx' };

@Injectable({ providedIn: 'root' })
export class ReportsService {
  private readonly http = inject(HttpClient);

  getDashboardReport(): Observable<DashboardReport> {
    return this.http.get<DashboardReport>(`${BASE_URL}/dashboard`);
  }

  getEmployeePerformance(employeeId: number): Observable<EmployeePerformanceReport> {
    return this.http.get<EmployeePerformanceReport>(`${BASE_URL}/employee-performance/${employeeId}`);
  }

  /** Reports export needs the bearer token attached (unlike the deliverable-download anchor
   * pattern, which relies on the browser's own navigation and can't carry an in-memory-only
   * access token), so this fetches as a blob through HttpClient (which does go through
   * auth.interceptor.ts) and triggers a save via a temporary anchor. */
  export(type: ReportExportType, format: ReportExportFormat, employeeId?: number): void {
    const params: Record<string, string> = { type, format };
    if (employeeId !== undefined) params['employeeId'] = String(employeeId);

    this.http.get(`${BASE_URL}/export`, { params, responseType: 'blob', observe: 'response' }).subscribe((response) => {
      const blob = response.body;
      if (!blob) return;

      const fileName = this.extractFileName(response.headers.get('content-disposition')) ?? `${type.toLowerCase()}-report.${EXTENSION_BY_FORMAT[format]}`;
      const url = window.URL.createObjectURL(blob);
      const anchor = document.createElement('a');
      anchor.href = url;
      anchor.download = fileName;
      anchor.click();
      window.URL.revokeObjectURL(url);
    });
  }

  private extractFileName(contentDisposition: string | null): string | null {
    if (!contentDisposition) return null;
    const match = /filename\*?=(?:UTF-8'')?"?([^";]+)"?/i.exec(contentDisposition);
    return match ? decodeURIComponent(match[1]) : null;
  }
}
