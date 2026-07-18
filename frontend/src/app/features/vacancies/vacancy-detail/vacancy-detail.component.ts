import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { StatusBadgeComponent } from '../../../shared/ui/status-badge/status-badge.component';
import { VacanciesService } from '../vacancies.service';
import { Vacancy } from '../vacancy.model';

@Component({
  selector: 'sz-vacancy-detail',
  imports: [DatePipe, MatButtonModule, MatIconModule, MatProgressSpinnerModule, RouterLink, StatusBadgeComponent],
  templateUrl: './vacancy-detail.component.html',
  styleUrl: './vacancy-detail.component.scss',
})
export class VacancyDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly vacanciesService = inject(VacanciesService);
  private readonly dialog = inject(MatDialog);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly vacancy = signal<Vacancy | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly isTransitioning = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  ngOnInit(): void {
    this.load();
  }

  private load(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.isLoading.set(true);
    this.vacanciesService.getById(id).subscribe({
      next: (vacancy) => {
        this.vacancy.set(vacancy);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  publish(): void {
    this.transition(this.vacanciesService.publish(this.vacancy()!.id));
  }

  close(): void {
    this.transition(this.vacanciesService.close(this.vacancy()!.id));
  }

  archive(): void {
    const ref = this.dialog.open(ConfirmDialogComponent, {
      data: { title: 'Archive vacancy', message: 'Archived vacancies are removed from the public careers portal. Continue?', confirmLabel: 'Archive', destructive: true },
    });
    ref.afterClosed().subscribe((confirmed) => {
      if (confirmed) this.transition(this.vacanciesService.archive(this.vacancy()!.id));
    });
  }

  private transition(request$: ReturnType<VacanciesService['publish']>): void {
    this.isTransitioning.set(true);
    this.errorMessage.set(null);
    request$.subscribe({
      next: (vacancy) => {
        this.vacancy.set(vacancy);
        this.isTransitioning.set(false);
      },
      error: (error: unknown) => {
        this.isTransitioning.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'That action is not available right now.');
      },
    });
  }
}
