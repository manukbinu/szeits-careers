import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { RouterLink } from '@angular/router';
import { debounceTime } from 'rxjs';
import { EMPLOYMENT_TYPES, WORK_MODES, humanizeEnum } from '../../../core/models/enums';
import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state.component';
import { CareersService } from '../careers.service';
import { PublicDepartment, PublicVacancyFilter, PublicVacancyListItem } from '../careers.model';

@Component({
  selector: 'sz-vacancy-list',
  imports: [ReactiveFormsModule, MatFormFieldModule, MatSelectModule, MatInputModule, MatProgressSpinnerModule, RouterLink, EmptyStateComponent],
  templateUrl: './vacancy-list.component.html',
  styleUrl: './vacancy-list.component.scss',
})
export class VacancyListComponent implements OnInit {
  private readonly careersService = inject(CareersService);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly employmentTypes = EMPLOYMENT_TYPES;
  protected readonly workModes = WORK_MODES;
  protected readonly departments = signal<PublicDepartment[]>([]);
  protected readonly vacancies = signal<PublicVacancyListItem[]>([]);
  protected readonly isLoading = signal(true);

  protected readonly filterForm = new FormGroup({
    departmentId: new FormControl<number | null>(null),
    employmentType: new FormControl<string | null>(null),
    workMode: new FormControl<string | null>(null),
    location: new FormControl(''),
  });

  ngOnInit(): void {
    this.careersService.getDepartments().subscribe((departments) => this.departments.set(departments));
    this.load();

    this.filterForm.valueChanges.pipe(debounceTime(300)).subscribe(() => this.load());
  }

  private load(): void {
    this.isLoading.set(true);
    const raw = this.filterForm.getRawValue();
    const filter: PublicVacancyFilter = {
      departmentId: raw.departmentId ?? undefined,
      employmentType: (raw.employmentType as PublicVacancyFilter['employmentType']) ?? undefined,
      workMode: (raw.workMode as PublicVacancyFilter['workMode']) ?? undefined,
      location: raw.location || undefined,
    };

    this.careersService.getVacancies(filter, 1, 50).subscribe({
      next: (result) => {
        this.vacancies.set(result.items);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
