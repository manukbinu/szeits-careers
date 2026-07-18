import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { debounceTime } from 'rxjs';
import { VACANCY_STATUSES, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { StatusBadgeComponent } from '../../../shared/ui/status-badge/status-badge.component';
import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state.component';
import { VacanciesService } from '../vacancies.service';
import { VacancyListItem } from '../vacancy.model';

@Component({
  selector: 'sz-vacancy-list',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    MatTableModule,
    RouterLink,
    StatusBadgeComponent,
    EmptyStateComponent,
    HasPermissionDirective,
  ],
  templateUrl: './vacancy-list.component.html',
  styleUrl: './vacancy-list.component.scss',
})
export class VacancyListComponent implements OnInit {
  private readonly vacanciesService = inject(VacanciesService);
  private readonly dialog = inject(MatDialog);
  private readonly route = inject(ActivatedRoute);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly statuses = VACANCY_STATUSES;
  protected readonly displayedColumns = ['title', 'department', 'type', 'status', 'openings', 'actions'];
  protected readonly vacancies = signal<VacancyListItem[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly deleteErrorMessage = signal<string | null>(null);

  protected readonly filterForm = new FormGroup({
    status: new FormControl<string | null>(null),
    search: new FormControl(''),
  });

  ngOnInit(): void {
    const status = this.route.snapshot.queryParamMap.get('status');
    if (status) this.filterForm.controls.status.setValue(status);

    this.load();
    this.filterForm.valueChanges.pipe(debounceTime(300)).subscribe(() => this.load());
  }

  deleteVacancy(vacancy: VacancyListItem): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: { title: 'Delete vacancy', message: `Delete "${vacancy.title}"? This cannot be undone.`, confirmLabel: 'Delete', destructive: true },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.deleteErrorMessage.set(null);
        this.vacanciesService.delete(vacancy.id).subscribe({
          next: () => this.load(),
          error: (error: unknown) => {
            const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
            this.deleteErrorMessage.set(problem?.title ?? 'Could not delete the vacancy.');
          },
        });
      });
  }

  private load(): void {
    this.isLoading.set(true);
    const raw = this.filterForm.getRawValue();
    this.vacanciesService
      .getAll({ status: (raw.status as VacancyListItem['status']) ?? undefined, search: raw.search || undefined }, 1, 50)
      .subscribe({
        next: (result) => {
          this.vacancies.set(result.items);
          this.isLoading.set(false);
        },
        error: () => this.isLoading.set(false),
      });
  }
}
