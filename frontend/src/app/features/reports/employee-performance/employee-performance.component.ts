import { formatDate } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { ChartConfiguration } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';
import { SessionStore } from '../../../core/auth/session.store';
import { ThemeService } from '../../../core/theme/theme.service';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { StatCardComponent } from '../../../shared/ui/stat-card/stat-card.component';
import { baseChartOptions, chartPalette } from '../charts/chart-theme';
import { EmployeePerformanceReport, ReportsService } from '../reports.service';

@Component({
  selector: 'sz-employee-performance',
  imports: [MatButtonModule, MatIconModule, BaseChartDirective, StatCardComponent, HasPermissionDirective],
  templateUrl: './employee-performance.component.html',
  styleUrl: './employee-performance.component.scss',
})
export class EmployeePerformanceComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly reportsService = inject(ReportsService);
  private readonly sessionStore = inject(SessionStore);
  private readonly themeService = inject(ThemeService);
  private readonly router = inject(Router);

  protected readonly rolePrefix = computed(() => '/' + this.router.url.split('/')[1]);
  protected readonly report = signal<EmployeePerformanceReport | null>(null);
  protected readonly employeeId = signal<number | null>(null);

  protected readonly weeklyTrendChart = computed<ChartConfiguration<'bar'>['data'] | null>(() => {
    const report = this.report();
    if (!report) return null;
    const palette = chartPalette(this.themeService.isDark());
    return {
      labels: report.weeklyCompletionTrend.map((entry) => this.weekLabel(entry.weekStart)),
      datasets: [{ label: 'Completed tasks', data: report.weeklyCompletionTrend.map((entry) => entry.completed), backgroundColor: palette[0] }],
    };
  });

  protected readonly monthlyTrendChart = computed<ChartConfiguration<'bar'>['data'] | null>(() => {
    const report = this.report();
    if (!report) return null;
    const palette = chartPalette(this.themeService.isDark());
    return {
      labels: report.monthlyCompletionTrend.map((entry) => this.monthLabel(entry.year, entry.month)),
      datasets: [{ label: 'Completed tasks', data: report.monthlyCompletionTrend.map((entry) => entry.completed), backgroundColor: palette[1] }],
    };
  });

  protected readonly chartOptions = computed(() => baseChartOptions(this.themeService.isDark()));

  ngOnInit(): void {
    const routeId = this.route.snapshot.paramMap.get('id');
    const id = routeId ? Number(routeId) : this.sessionStore.currentUser()?.employeeId;
    if (!id) return;

    this.employeeId.set(id);
    this.reportsService.getEmployeePerformance(id).subscribe((report) => this.report.set(report));
  }

  export(): void {
    const id = this.employeeId();
    if (id) this.reportsService.export('EmployeePerformance', 'Pdf', id);
  }

  private weekLabel(weekStart: string): string {
    return formatDate(new Date(weekStart), 'dd/MM', 'en-US');
  }

  private monthLabel(year: number, month: number): string {
    return formatDate(new Date(year, month - 1, 1), 'MM/yyyy', 'en-US');
  }
}
