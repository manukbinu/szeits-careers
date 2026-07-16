import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state.component';
import { AuditLog, AuditLogsService } from '../audit-logs.service';

@Component({
  selector: 'sz-audit-log-list',
  imports: [DatePipe, MatTableModule, MatProgressSpinnerModule, EmptyStateComponent],
  templateUrl: './audit-log-list.component.html',
  styleUrl: './audit-log-list.component.scss',
})
export class AuditLogListComponent implements OnInit {
  private readonly auditLogsService = inject(AuditLogsService);

  protected readonly displayedColumns = ['createdAt', 'actor', 'action', 'entity', 'changes', 'ipAddress'];
  protected readonly logs = signal<AuditLog[]>([]);
  protected readonly isLoading = signal(true);

  ngOnInit(): void {
    this.auditLogsService.getRecent(50).subscribe({
      next: (result) => {
        this.logs.set(result.items);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
