import { Component, OnInit, inject, signal } from '@angular/core';
import { SessionStore } from '../../../core/auth/session.store';
import { StatCardComponent } from '../../../shared/ui/stat-card/stat-card.component';
import { DashboardReport, ReportsService } from '../../reports/reports.service';

@Component({
  selector: 'sz-super-admin-dashboard',
  imports: [StatCardComponent],
  templateUrl: './super-admin-dashboard.component.html',
  styleUrl: '../dashboard-shell.scss',
})
export class SuperAdminDashboardComponent implements OnInit {
  private readonly reportsService = inject(ReportsService);

  protected readonly sessionStore = inject(SessionStore);
  protected readonly report = signal<DashboardReport | null>(null);

  ngOnInit(): void {
    this.reportsService.getDashboardReport().subscribe((report) => this.report.set(report));
  }
}
