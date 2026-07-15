import { Component, inject } from '@angular/core';
import { SessionStore } from '../../../core/auth/session.store';

@Component({
  selector: 'sz-admin-dashboard',
  templateUrl: './admin-dashboard.component.html',
  styleUrl: '../dashboard-shell.scss',
})
export class AdminDashboardComponent {
  protected readonly sessionStore = inject(SessionStore);
}
