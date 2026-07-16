import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { RoleNames } from '../../../core/auth/role-names';
import { SessionStore } from '../../../core/auth/session.store';
import { ApplicationsService } from '../../applications/applications.service';
import { CareersService } from '../careers.service';
import { PublicVacancyDetail } from '../careers.model';

@Component({
  selector: 'sz-vacancy-detail',
  imports: [MatButtonModule, MatIconModule, MatProgressSpinnerModule, RouterLink],
  templateUrl: './vacancy-detail.component.html',
  styleUrl: './vacancy-detail.component.scss',
})
export class VacancyDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly careersService = inject(CareersService);
  private readonly applicationsService = inject(ApplicationsService);

  protected readonly sessionStore = inject(SessionStore);
  protected readonly humanizeEnum = humanizeEnum;
  protected readonly vacancy = signal<PublicVacancyDetail | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly isApplying = signal(false);
  protected readonly applyMessage = signal<string | null>(null);
  protected readonly applyError = signal<string | null>(null);

  protected readonly isCandidate = () => this.sessionStore.hasRole(RoleNames.Candidate);

  ngOnInit(): void {
    const slug = this.route.snapshot.paramMap.get('slug')!;
    this.careersService.getVacancyBySlug(slug).subscribe({
      next: (vacancy) => {
        this.vacancy.set(vacancy);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  apply(): void {
    if (!this.sessionStore.isAuthenticated()) {
      this.router.navigateByUrl('/auth/login');
      return;
    }

    const vacancy = this.vacancy();
    if (!vacancy) return;

    this.isApplying.set(true);
    this.applyError.set(null);

    this.applicationsService.applyBySlug(vacancy.slug).subscribe({
      next: () => {
        this.isApplying.set(false);
        this.applyMessage.set('Your application was submitted successfully.');
      },
      error: (error: unknown) => {
        this.isApplying.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.applyError.set(problem?.title ?? 'Could not submit your application.');
      },
    });
  }
}
