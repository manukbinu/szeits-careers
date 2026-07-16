import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { ApplicationStatus, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { StatusBadgeComponent } from '../../../shared/ui/status-badge/status-badge.component';
import { ApplicationsService } from '../applications.service';
import { Application } from '../application.model';

const NEXT_STATUSES: Record<ApplicationStatus, ApplicationStatus[]> = {
  Applied: ['UnderReview', 'Rejected'],
  UnderReview: ['Shortlisted', 'Rejected'],
  Shortlisted: ['InterviewScheduled', 'Rejected'],
  InterviewScheduled: ['TechnicalRound', 'HRRound', 'Rejected'],
  TechnicalRound: ['HRRound', 'Selected', 'Rejected'],
  HRRound: ['Selected', 'Rejected'],
  Selected: ['OfferReleased', 'Rejected'],
  OfferReleased: ['Joined', 'Rejected'],
  Joined: [],
  Rejected: [],
  Withdrawn: [],
};

@Component({
  selector: 'sz-application-detail',
  imports: [DatePipe, ReactiveFormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatProgressSpinnerModule, MatSelectModule, RouterLink, StatusBadgeComponent],
  templateUrl: './application-detail.component.html',
  styleUrl: './application-detail.component.scss',
})
export class ApplicationDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly applicationsService = inject(ApplicationsService);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly application = signal<Application | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly isTransitioning = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly rejectionReasonControl = new FormControl('');

  protected get nextStatuses(): ApplicationStatus[] {
    const status = this.application()?.status;
    return status ? NEXT_STATUSES[status] : [];
  }

  ngOnInit(): void {
    this.load();
  }

  private load(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.isLoading.set(true);
    this.applicationsService.getById(id).subscribe({
      next: (application) => {
        this.application.set(application);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  moveTo(newStatus: ApplicationStatus): void {
    const application = this.application();
    if (!application) return;

    if (newStatus === 'Rejected' && !this.rejectionReasonControl.value?.trim()) {
      this.errorMessage.set('A rejection reason is required.');
      return;
    }

    this.isTransitioning.set(true);
    this.errorMessage.set(null);

    this.applicationsService.updateStatus(application.id, { newStatus, rejectionReason: this.rejectionReasonControl.value || undefined }).subscribe({
      next: (updated) => {
        this.application.set(updated);
        this.isTransitioning.set(false);
        this.rejectionReasonControl.setValue('');
      },
      error: (error: unknown) => {
        this.isTransitioning.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'That move is not allowed.');
      },
    });
  }
}
