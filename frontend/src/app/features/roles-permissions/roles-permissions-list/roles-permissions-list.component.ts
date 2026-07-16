import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state.component';
import { RolesPermissionsMatrix, RolesPermissionsService } from '../roles-permissions.service';

interface PermissionRowView {
  module: string;
  code: string;
  description: string | null;
  grantedByRoleId: Record<number, boolean>;
}

@Component({
  selector: 'sz-roles-permissions-list',
  imports: [MatTableModule, MatIconModule, MatProgressSpinnerModule, EmptyStateComponent],
  templateUrl: './roles-permissions-list.component.html',
  styleUrl: './roles-permissions-list.component.scss',
})
export class RolesPermissionsListComponent implements OnInit {
  private readonly rolesPermissionsService = inject(RolesPermissionsService);

  protected readonly matrix = signal<RolesPermissionsMatrix | null>(null);
  protected readonly isLoading = signal(true);

  protected readonly displayedColumns = computed(() => ['permission', ...(this.matrix()?.roles.map((r) => `role-${r.id}`) ?? [])]);

  protected readonly rows = computed<PermissionRowView[]>(() => {
    const matrix = this.matrix();
    if (!matrix) return [];
    return matrix.permissions.map((p) => ({
      module: p.module ?? 'Other',
      code: p.code,
      description: p.description,
      grantedByRoleId: Object.fromEntries(matrix.roles.map((r) => [r.id, p.grantedToRoleNames.includes(r.name)])),
    }));
  });

  ngOnInit(): void {
    this.rolesPermissionsService.getMatrix().subscribe({
      next: (matrix) => {
        this.matrix.set(matrix);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
