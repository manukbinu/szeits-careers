import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { SessionStore } from '../../../core/auth/session.store';
import { DashboardService, EmployeeDashboardStats } from '../dashboard.service';

@Component({
  selector: 'sz-employee-dashboard',
  imports: [RouterLink],
  templateUrl: './employee-dashboard.component.html',
  styleUrl: '../dashboard-shell.scss',
})
export class EmployeeDashboardComponent implements OnInit {
  private readonly dashboardService = inject(DashboardService);

  protected readonly sessionStore = inject(SessionStore);
  protected readonly stats = signal<EmployeeDashboardStats | null>(null);

  ngOnInit(): void {
    this.dashboardService.getMyStats().subscribe((stats) => this.stats.set(stats));
  }
}
