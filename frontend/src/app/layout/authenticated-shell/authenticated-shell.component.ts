import { DatePipe, Location } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { MatBadgeModule } from '@angular/material/badge';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { AuthService } from '../../core/auth/auth.service';
import { RoleNames } from '../../core/auth/role-names';
import { SessionStore } from '../../core/auth/session.store';
import { ThemeService } from '../../core/theme/theme.service';
import { humanizeEnum } from '../../core/models/enums';
import { Notification } from '../../features/notifications/notification.model';
import { NotificationsService } from '../../features/notifications/notifications.service';

interface NavItem {
  label: string;
  icon: string;
  route: string;
}

function recruitmentNavItems(base: string): NavItem[] {
  return [
    { label: 'Departments', icon: 'apartment', route: `${base}/departments` },
    { label: 'Vacancies', icon: 'work', route: `${base}/vacancies` },
    { label: 'Candidates', icon: 'people', route: `${base}/candidates` },
    { label: 'Applications', icon: 'assignment', route: `${base}/applications` },
    { label: 'Employees', icon: 'badge', route: `${base}/employees` },
    { label: 'Projects', icon: 'folder', route: `${base}/projects` },
    { label: 'Tasks', icon: 'checklist', route: `${base}/tasks` },
  ];
}

const ACCOUNT_ROUTE_BY_ROLE: Record<string, string> = {
  [RoleNames.SuperAdmin]: '/super-admin/account',
  [RoleNames.HR]: '/hr/account',
  [RoleNames.Admin]: '/admin/account',
  [RoleNames.Employee]: '/employee/account',
  [RoleNames.Candidate]: '/candidate/account',
};

const NAV_BY_ROLE: Record<string, NavItem[]> = {
  [RoleNames.SuperAdmin]: [
    { label: 'Dashboard', icon: 'dashboard', route: '/super-admin' },
    { label: 'Staff accounts', icon: 'admin_panel_settings', route: '/super-admin/accounts' },
    ...recruitmentNavItems('/super-admin'),
    { label: 'Reports', icon: 'bar_chart', route: '/super-admin/reports' },
    { label: 'Roles & Permissions', icon: 'security', route: '/super-admin/roles-permissions' },
    { label: 'Audit Log', icon: 'history', route: '/super-admin/audit-log' },
  ],
  [RoleNames.HR]: [
    { label: 'Dashboard', icon: 'dashboard', route: '/hr' },
    ...recruitmentNavItems('/hr'),
    { label: 'Reports', icon: 'bar_chart', route: '/hr/reports' },
  ],
  [RoleNames.Admin]: [
    { label: 'Dashboard', icon: 'dashboard', route: '/admin' },
    ...recruitmentNavItems('/admin'),
    { label: 'Reports', icon: 'bar_chart', route: '/admin/reports' },
  ],
  [RoleNames.Employee]: [
    { label: 'Dashboard', icon: 'dashboard', route: '/employee' },
    { label: 'My tasks', icon: 'checklist', route: '/employee/tasks' },
    { label: 'My interviews', icon: 'event', route: '/employee/interviews' },
    { label: 'My performance', icon: 'trending_up', route: '/employee/performance' },
  ],
  [RoleNames.Candidate]: [
    { label: 'Dashboard', icon: 'dashboard', route: '/candidate' },
    { label: 'Browse vacancies', icon: 'work', route: '/careers' },
    { label: 'My applications', icon: 'assignment', route: '/candidate/applications' },
    { label: 'My profile', icon: 'person', route: '/candidate/profile' },
  ],
};

@Component({
  selector: 'sz-authenticated-shell',
  imports: [
    DatePipe,
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    MatToolbarModule,
    MatSidenavModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatMenuModule,
    MatBadgeModule,
  ],
  templateUrl: './authenticated-shell.component.html',
  styleUrl: './authenticated-shell.component.scss',
})
export class AuthenticatedShellComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly location = inject(Location);
  private readonly notificationsService = inject(NotificationsService);

  protected readonly sessionStore = inject(SessionStore);
  protected readonly theme = inject(ThemeService);
  protected readonly humanizeEnum = humanizeEnum;

  protected readonly notifications = signal<Notification[]>([]);
  protected readonly unreadCount = signal(0);

  protected readonly navItems = computed<NavItem[]>(() => {
    const user = this.sessionStore.currentUser();
    if (!user) return [];
    return user.roles.flatMap((role) => NAV_BY_ROLE[role] ?? []);
  });

  protected readonly accountRoute = computed<string>(() => {
    const user = this.sessionStore.currentUser();
    const role = user?.roles.find((r) => ACCOUNT_ROUTE_BY_ROLE[r]);
    return role ? ACCOUNT_ROUTE_BY_ROLE[role] : '/';
  });

  protected readonly currentUrl = signal(this.router.url);

  /** Hidden on the 5 role dashboards (bare role root) and anywhere under Reports — everywhere
   * else gets a back button, per-page, with no need to track individual routes. */
  protected readonly showBackButton = computed(() => {
    const path = this.currentUrl().split('?')[0];
    const segments = path.split('/').filter(Boolean);
    if (segments.length <= 1) return false;
    return !segments.includes('reports') && !segments.includes('performance');
  });

  ngOnInit(): void {
    this.loadNotifications();
    this.router.events.pipe(filter((event) => event instanceof NavigationEnd)).subscribe(() => this.currentUrl.set(this.router.url));
  }

  goBack(): void {
    this.location.back();
  }

  loadNotifications(): void {
    this.notificationsService.getMine().subscribe((notifications) => this.notifications.set(notifications));
    this.notificationsService.getUnreadCount().subscribe((count) => this.unreadCount.set(count));
  }

  markAsRead(notification: Notification): void {
    if (notification.isRead) return;
    this.notificationsService.markAsRead(notification.id).subscribe(() => this.loadNotifications());
  }

  markAllAsRead(): void {
    this.notificationsService.markAllAsRead().subscribe(() => this.loadNotifications());
  }

  logout(): void {
    this.authService.logout().subscribe(() => this.router.navigateByUrl('/auth/login'));
  }
}
