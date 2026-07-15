import { Component, inject } from '@angular/core';
import { SessionStore } from '../../../core/auth/session.store';

@Component({
  selector: 'sz-super-admin-dashboard',
  templateUrl: './super-admin-dashboard.component.html',
  styleUrl: '../dashboard-shell.scss',
})
export class SuperAdminDashboardComponent {
  protected readonly sessionStore = inject(SessionStore);
}
