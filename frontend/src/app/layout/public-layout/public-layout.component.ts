import { Component, computed, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink, RouterOutlet } from '@angular/router';
import { getDashboardRouteForRoles } from '../../core/auth/role-names';
import { SessionStore } from '../../core/auth/session.store';

@Component({
  selector: 'sz-public-layout',
  imports: [RouterLink, RouterOutlet, MatButtonModule],
  templateUrl: './public-layout.component.html',
  styleUrl: './public-layout.component.scss',
})
export class PublicLayoutComponent {
  protected readonly sessionStore = inject(SessionStore);
  protected readonly currentYear = new Date().getFullYear();

  protected readonly dashboardRoute = computed(() => {
    const user = this.sessionStore.currentUser();
    return user ? getDashboardRouteForRoles(user.roles) : null;
  });
}
