import { Location } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { ActivatedRoute, Router } from '@angular/router';
import { EMPLOYMENT_TYPES, WORK_MODES, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { SelectedSkill, SkillPickerComponent } from '../../../shared/ui/skill-picker/skill-picker.component';
import { Department } from '../../departments/department.model';
import { DepartmentsService } from '../../departments/departments.service';
import { VacanciesService } from '../vacancies.service';
import { VacancyFormRequest } from '../vacancy.model';

@Component({
  selector: 'sz-vacancy-form',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatDatepickerModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    SkillPickerComponent,
  ],
  templateUrl: './vacancy-form.component.html',
  styleUrl: './vacancy-form.component.scss',
})
export class VacancyFormComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly location = inject(Location);
  private readonly departmentsService = inject(DepartmentsService);
  private readonly vacanciesService = inject(VacanciesService);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly employmentTypes = EMPLOYMENT_TYPES;
  protected readonly workModes = WORK_MODES;
  protected readonly departments = signal<Department[]>([]);
  protected readonly requiredSkills = signal<SelectedSkill[]>([]);
  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  private editingId: number | null = null;
  protected get isEditMode(): boolean {
    return this.editingId !== null;
  }

  protected readonly form = new FormGroup({
    title: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] }),
    departmentId: new FormControl<number | null>(null, { validators: [Validators.required] }),
    description: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    responsibilities: new FormControl(''),
    requirements: new FormControl(''),
    employmentType: new FormControl<string>('FullTime', { nonNullable: true, validators: [Validators.required] }),
    workMode: new FormControl<string>('OnSite', { nonNullable: true, validators: [Validators.required] }),
    minExperienceYears: new FormControl<number | null>(null),
    maxExperienceYears: new FormControl<number | null>(null),
    location: new FormControl(''),
    minSalary: new FormControl<number | null>(null),
    maxSalary: new FormControl<number | null>(null),
    salaryCurrency: new FormControl('AED'),
    openingsCount: new FormControl(1, { nonNullable: true, validators: [Validators.required, Validators.min(1)] }),
    closingDate: new FormControl<Date | null>(null),
  });

  ngOnInit(): void {
    this.departmentsService.getAll().subscribe((departments) => this.departments.set(departments));

    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.editingId = Number(idParam);
      this.vacanciesService.getById(this.editingId).subscribe((vacancy) => {
        this.form.patchValue({
          title: vacancy.title,
          departmentId: vacancy.departmentId,
          description: vacancy.description,
          responsibilities: vacancy.responsibilities ?? '',
          requirements: vacancy.requirements ?? '',
          employmentType: vacancy.employmentType,
          workMode: vacancy.workMode,
          minExperienceYears: vacancy.minExperienceYears,
          maxExperienceYears: vacancy.maxExperienceYears,
          location: vacancy.location ?? '',
          minSalary: vacancy.minSalary,
          maxSalary: vacancy.maxSalary,
          salaryCurrency: vacancy.salaryCurrency ?? 'AED',
          openingsCount: vacancy.openingsCount,
          closingDate: vacancy.closingDate ? new Date(vacancy.closingDate) : null,
        });
        this.requiredSkills.set(vacancy.requiredSkills.map((s) => ({ skillId: s.skillId, skillName: s.skillName })));
      });
    }
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const raw = this.form.getRawValue();
    const request: VacancyFormRequest = {
      title: raw.title,
      departmentId: raw.departmentId!,
      description: raw.description,
      responsibilities: raw.responsibilities || null,
      requirements: raw.requirements || null,
      employmentType: raw.employmentType as VacancyFormRequest['employmentType'],
      workMode: raw.workMode as VacancyFormRequest['workMode'],
      minExperienceYears: raw.minExperienceYears,
      maxExperienceYears: raw.maxExperienceYears,
      location: raw.location || null,
      countryId: null,
      minSalary: raw.minSalary,
      maxSalary: raw.maxSalary,
      salaryCurrency: raw.salaryCurrency || null,
      openingsCount: raw.openingsCount,
      closingDate: raw.closingDate ? formatDateOnly(raw.closingDate) : null,
      requiredSkills: this.requiredSkills().map((s) => ({ skillId: s.skillId, isRequired: true })),
    };

    const request$ = this.isEditMode
      ? this.vacanciesService.update(this.editingId!, request)
      : this.vacanciesService.create(request);

    request$.subscribe({
      next: (vacancy) => {
        this.isSubmitting.set(false);
        // Absolute nav (not relative) — 'new' and ':id/edit' sit at different route depths, so a
        // single relative '..' wouldn't resolve to the detail route from both.
        const rolePrefix = this.router.url.split('/')[1];
        this.router.navigateByUrl(`/${rolePrefix}/vacancies/${vacancy.id}`);
      },
      error: (error: unknown) => {
        this.isSubmitting.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'Could not save the vacancy.');
      },
    });
  }

  cancel(): void {
    this.location.back();
  }
}

function formatDateOnly(date: Date): string {
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
}
