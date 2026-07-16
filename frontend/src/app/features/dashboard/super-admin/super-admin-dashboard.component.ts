import { Component, OnInit, inject, signal } from '@angular/core';
import { SessionStore } from '../../../core/auth/session.store';
import { DashboardService, StaffDashboardStats } from '../dashboard.service';

@Component({
  selector: 'sz-super-admin-dashboard',
  templateUrl: './super-admin-dashboard.component.html',
  styleUrl: '../dashboard-shell.scss',
})
export class SuperAdminDashboardComponent implements OnInit {
  private readonly dashboardService = inject(DashboardService);

  protected readonly sessionStore = inject(SessionStore);
  protected readonly stats = signal<StaffDashboardStats | null>(null);

  ngOnInit(): void {
    this.dashboardService.getStaffStats().subscribe((stats) => this.stats.set(stats));
  }
}
