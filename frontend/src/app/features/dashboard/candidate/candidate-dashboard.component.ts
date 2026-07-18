import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink } from '@angular/router';
import { SessionStore } from '../../../core/auth/session.store';
import { ApplicationsService } from '../../applications/applications.service';
import { ApplicationListItem } from '../../applications/application.model';

const IN_REVIEW_STATUSES = new Set(['Applied', 'UnderReview', 'Shortlisted', 'InterviewScheduled', 'TechnicalRound', 'HRRound']);

@Component({
  selector: 'sz-candidate-dashboard',
  imports: [MatButtonModule, RouterLink],
  templateUrl: './candidate-dashboard.component.html',
  styleUrl: '../dashboard-shell.scss',
})
export class CandidateDashboardComponent implements OnInit {
  private readonly applicationsService = inject(ApplicationsService);

  protected readonly sessionStore = inject(SessionStore);
  protected readonly applications = signal<ApplicationListItem[] | null>(null);

  protected readonly submittedCount = computed(() => this.applications()?.length ?? null);
  protected readonly inReviewCount = computed(() => this.applications()?.filter((a) => IN_REVIEW_STATUSES.has(a.status)).length ?? null);
  protected readonly interviewsScheduledCount = computed(
    () => this.applications()?.filter((a) => a.status === 'InterviewScheduled').length ?? null,
  );

  ngOnInit(): void {
    this.applicationsService.getMyApplications().subscribe((applications) => this.applications.set(applications));
  }
}
