import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { debounceTime } from 'rxjs';
import { VACANCY_STATUSES, humanizeEnum } from '../../../core/models/enums';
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
  ],
  templateUrl: './vacancy-list.component.html',
  styleUrl: './vacancy-list.component.scss',
})
export class VacancyListComponent implements OnInit {
  private readonly vacanciesService = inject(VacanciesService);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly statuses = VACANCY_STATUSES;
  protected readonly displayedColumns = ['title', 'department', 'type', 'status', 'openings', 'actions'];
  protected readonly vacancies = signal<VacancyListItem[]>([]);
  protected readonly isLoading = signal(true);

  protected readonly filterForm = new FormGroup({
    status: new FormControl<string | null>(null),
    search: new FormControl(''),
  });

  ngOnInit(): void {
    this.load();
    this.filterForm.valueChanges.pipe(debounceTime(300)).subscribe(() => this.load());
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
