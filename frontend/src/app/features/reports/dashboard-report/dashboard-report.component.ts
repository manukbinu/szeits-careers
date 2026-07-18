import { formatDate } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { ChartConfiguration } from 'chart.js';
import { BaseChartDirective } from 'ng2-charts';
import { ThemeService } from '../../../core/theme/theme.service';
import { StatCardComponent } from '../../../shared/ui/stat-card/stat-card.component';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { baseChartOptions, chartPalette } from '../charts/chart-theme';
import { DashboardReport, ReportExportFormat, ReportExportType, ReportsService } from '../reports.service';

@Component({
  selector: 'sz-dashboard-report',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatSelectModule,
    BaseChartDirective,
    StatCardComponent,
    HasPermissionDirective,
  ],
  templateUrl: './dashboard-report.component.html',
  styleUrl: './dashboard-report.component.scss',
})
export class DashboardReportComponent implements OnInit {
  private readonly reportsService = inject(ReportsService);
  private readonly themeService = inject(ThemeService);
  private readonly router = inject(Router);

  protected readonly rolePrefix = computed(() => '/' + this.router.url.split('/')[1]);
  protected readonly report = signal<DashboardReport | null>(null);
  protected readonly exportType = new FormControl<ReportExportType>('Dashboard', { nonNullable: true });

  protected readonly applicationsPerMonthChart = computed<ChartConfiguration<'bar'>['data'] | null>(() => {
    const report = this.report();
    if (!report) return null;
    const palette = chartPalette(this.themeService.isDark());
    return {
      labels: report.applicationsPerMonth.map((entry) => this.monthLabel(entry.year, entry.month)),
      datasets: [{ label: 'Applications', data: report.applicationsPerMonth.map((entry) => entry.count), backgroundColor: palette[0] }],
    };
  });

  protected readonly hiringFunnelChart = computed<ChartConfiguration<'bar'>['data'] | null>(() => {
    const report = this.report();
    if (!report) return null;
    const palette = chartPalette(this.themeService.isDark());
    return {
      labels: report.hiringFunnel.map((entry) => entry.status),
      datasets: [{ label: 'Candidates', data: report.hiringFunnel.map((entry) => entry.count), backgroundColor: palette[1] }],
    };
  });

  protected readonly taskCompletionChart = computed<ChartConfiguration<'bar'>['data'] | null>(() => {
    const report = this.report();
    if (!report) return null;
    const palette = chartPalette(this.themeService.isDark());
    return {
      labels: report.taskCompletionTrend.map((entry) => this.monthLabel(entry.year, entry.month)),
      datasets: [
        { label: 'Completed', data: report.taskCompletionTrend.map((entry) => entry.completed), backgroundColor: palette[0] },
        { label: 'Not completed', data: report.taskCompletionTrend.map((entry) => entry.notCompleted), backgroundColor: palette[2] },
      ],
    };
  });

  protected readonly chartOptions = computed(() => baseChartOptions(this.themeService.isDark()));

  ngOnInit(): void {
    this.reportsService.getDashboardReport().subscribe((report) => this.report.set(report));
  }

  export(format: ReportExportFormat): void {
    this.reportsService.export(this.exportType.value, format);
  }

  private monthLabel(year: number, month: number): string {
    return formatDate(new Date(year, month - 1, 1), 'MM/yyyy', 'en-US');
  }
}
