import { Component, computed, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { RoleNames } from '../../core/auth/role-names';
import { SessionStore } from '../../core/auth/session.store';
import { ThemeService } from '../../core/theme/theme.service';

interface NavItem {
  label: string;
  icon: string;
  route: string;
}

const NAV_BY_ROLE: Record<string, NavItem[]> = {
  [RoleNames.SuperAdmin]: [
    { label: 'Dashboard', icon: 'dashboard', route: '/super-admin' },
    { label: 'Staff accounts', icon: 'admin_panel_settings', route: '/super-admin/accounts' },
  ],
  [RoleNames.HR]: [{ label: 'Dashboard', icon: 'dashboard', route: '/hr' }],
  [RoleNames.Admin]: [{ label: 'Dashboard', icon: 'dashboard', route: '/admin' }],
  [RoleNames.Employee]: [{ label: 'Dashboard', icon: 'dashboard', route: '/employee' }],
  [RoleNames.Candidate]: [{ label: 'Dashboard', icon: 'dashboard', route: '/candidate' }],
};

@Component({
  selector: 'sz-authenticated-shell',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, MatToolbarModule, MatSidenavModule, MatListModule, MatIconModule, MatButtonModule, MatMenuModule],
  templateUrl: './authenticated-shell.component.html',
  styleUrl: './authenticated-shell.component.scss',
})
export class AuthenticatedShellComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly sessionStore = inject(SessionStore);
  protected readonly theme = inject(ThemeService);

  protected readonly navItems = computed<NavItem[]>(() => {
    const user = this.sessionStore.currentUser();
    if (!user) return [];
    return user.roles.flatMap((role) => NAV_BY_ROLE[role] ?? []);
  });

  logout(): void {
    this.authService.logout().subscribe(() => this.router.navigateByUrl('/auth/login'));
  }
}
