import { Component, inject } from '@angular/core';
import { SessionStore } from '../../../core/auth/session.store';

@Component({
  selector: 'sz-candidate-dashboard',
  templateUrl: './candidate-dashboard.component.html',
  styleUrl: '../dashboard-shell.scss',
})
export class CandidateDashboardComponent {
  protected readonly sessionStore = inject(SessionStore);
}
