import { Component, inject } from '@angular/core';
import { SessionStore } from '../../../core/auth/session.store';

@Component({
  selector: 'sz-employee-dashboard',
  templateUrl: './employee-dashboard.component.html',
  styleUrl: '../dashboard-shell.scss',
})
export class EmployeeDashboardComponent {
  protected readonly sessionStore = inject(SessionStore);
}
