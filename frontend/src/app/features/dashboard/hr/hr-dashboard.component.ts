import { Component, inject } from '@angular/core';
import { SessionStore } from '../../../core/auth/session.store';

@Component({
  selector: 'sz-hr-dashboard',
  templateUrl: './hr-dashboard.component.html',
  styleUrl: '../dashboard-shell.scss',
})
export class HrDashboardComponent {
  protected readonly sessionStore = inject(SessionStore);
}
