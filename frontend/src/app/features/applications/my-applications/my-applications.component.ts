import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { RouterLink } from '@angular/router';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state.component';
import { StatusBadgeComponent } from '../../../shared/ui/status-badge/status-badge.component';
import { ApplicationsService } from '../applications.service';
import { ApplicationListItem } from '../application.model';

const WITHDRAWABLE_STATUSES = new Set(['Applied', 'UnderReview', 'Shortlisted', 'InterviewScheduled', 'TechnicalRound', 'HRRound', 'Selected', 'OfferReleased']);

@Component({
  selector: 'sz-my-applications',
  imports: [DatePipe, MatButtonModule, MatIconModule, MatProgressSpinnerModule, RouterLink, StatusBadgeComponent, EmptyStateComponent],
  templateUrl: './my-applications.component.html',
  styleUrl: './my-applications.component.scss',
})
export class MyApplicationsComponent implements OnInit {
  private readonly applicationsService = inject(ApplicationsService);
  private readonly dialog = inject(MatDialog);

  protected readonly applications = signal<ApplicationListItem[]>([]);
  protected readonly isLoading = signal(true);

  ngOnInit(): void {
    this.load();
  }

  canWithdraw(status: string): boolean {
    return WITHDRAWABLE_STATUSES.has(status);
  }

  withdraw(application: ApplicationListItem): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Withdraw application', message: `Withdraw your application for "${application.vacancyTitle}"?`, confirmLabel: 'Withdraw', destructive: true },
    });
    ref.afterClosed().subscribe((confirmed) => {
      if (confirmed) this.applicationsService.withdraw(application.id).subscribe(() => this.load());
    });
  }

  private load(): void {
    this.isLoading.set(true);
    this.applicationsService.getMyApplications().subscribe({
      next: (applications) => {
        this.applications.set(applications);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
