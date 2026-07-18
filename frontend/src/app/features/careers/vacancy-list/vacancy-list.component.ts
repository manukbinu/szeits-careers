import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { RouterLink } from '@angular/router';
import { debounceTime } from 'rxjs';
import { RoleNames, getDashboardRouteForRoles } from '../../../core/auth/role-names';
import { SessionStore } from '../../../core/auth/session.store';
import { EMPLOYMENT_TYPES, WORK_MODES, humanizeEnum } from '../../../core/models/enums';
import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state.component';
import { CareersService } from '../careers.service';
import { PublicDepartment, PublicVacancyFilter, PublicVacancyListItem } from '../careers.model';

@Component({
  selector: 'sz-vacancy-list',
  imports: [ReactiveFormsModule, MatFormFieldModule, MatIconModule, MatSelectModule, MatInputModule, MatProgressSpinnerModule, RouterLink, EmptyStateComponent],
  templateUrl: './vacancy-list.component.html',
  styleUrl: './vacancy-list.component.scss',
})
export class VacancyListComponent implements OnInit {
  private readonly careersService = inject(CareersService);
  private readonly sessionStore = inject(SessionStore);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly employmentTypes = EMPLOYMENT_TYPES;
  protected readonly workModes = WORK_MODES;
  protected readonly departments = signal<PublicDepartment[]>([]);
  protected readonly vacancies = signal<PublicVacancyListItem[]>([]);
  protected readonly isLoading = signal(true);

  protected readonly backLink = computed(() => {
    const user = this.sessionStore.currentUser();
    if (!user) return null;
    return user.roles.includes(RoleNames.Candidate)
      ? { route: '/candidate/applications', label: 'My applications' }
      : { route: getDashboardRouteForRoles(user.roles), label: 'Back to dashboard' };
  });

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
