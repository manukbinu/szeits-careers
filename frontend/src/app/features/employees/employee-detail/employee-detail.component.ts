import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { EMPLOYMENT_STATUSES, EMPLOYMENT_TYPES, EmploymentStatus, EmploymentType, WORK_MODES, WorkMode, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { StatusBadgeComponent } from '../../../shared/ui/status-badge/status-badge.component';
import { Department } from '../../departments/department.model';
import { DepartmentsService } from '../../departments/departments.service';
import { Employee, EmployeeListItem } from '../employee.model';
import { EmployeesService } from '../employees.service';

@Component({
  selector: 'sz-employee-detail',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatProgressSpinnerModule,
    RouterLink,
    StatusBadgeComponent,
    HasPermissionDirective,
  ],
  templateUrl: './employee-detail.component.html',
  styleUrl: './employee-detail.component.scss',
})
export class EmployeeDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly employeesService = inject(EmployeesService);
  private readonly departmentsService = inject(DepartmentsService);
  private readonly dialog = inject(MatDialog);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly employmentTypes = EMPLOYMENT_TYPES;
  protected readonly workModes = WORK_MODES;
  protected readonly employmentStatuses = EMPLOYMENT_STATUSES;

  protected readonly employee = signal<Employee | null>(null);
  protected readonly departments = signal<Department[]>([]);
  protected readonly managers = signal<EmployeeListItem[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly isSaving = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly form = new FormGroup({
    jobTitle: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(150)] }),
    departmentId: new FormControl<number | null>(null, { validators: [Validators.required] }),
    managerId: new FormControl<number | null>(null),
    employmentType: new FormControl<EmploymentType>('FullTime', { nonNullable: true, validators: [Validators.required] }),
    workMode: new FormControl<WorkMode>('OnSite', { nonNullable: true, validators: [Validators.required] }),
    employmentStatus: new FormControl<EmploymentStatus>('Active', { nonNullable: true, validators: [Validators.required] }),
    workEmail: new FormControl(''),
    baseSalary: new FormControl<number | null>(null),
    salaryCurrency: new FormControl(''),
  });

  ngOnInit(): void {
    this.departmentsService.getAll().subscribe((departments) => this.departments.set(departments));
    this.employeesService.getAll().subscribe((employees) => this.managers.set(employees));
    this.load();
  }

  save(): void {
    const employee = this.employee();
    if (!employee || this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set(null);

    const { jobTitle, departmentId, managerId, employmentType, workMode, employmentStatus, workEmail, baseSalary, salaryCurrency } =
      this.form.getRawValue();
    this.employeesService
      .update(employee.id, {
        jobTitle,
        departmentId: departmentId!,
        managerId,
        employmentType,
        workMode,
        employmentStatus,
        workEmail: workEmail || null,
        baseSalary,
        salaryCurrency: salaryCurrency || null,
      })
      .subscribe({
        next: (updated) => {
          this.isSaving.set(false);
          this.employee.set(updated);
        },
        error: (error: unknown) => {
          this.isSaving.set(false);
          const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
          this.errorMessage.set(problem?.title ?? 'Could not save changes.');
        },
      });
  }

  cancel(): void {
    this.errorMessage.set(null);
    this.load();
  }

  terminate(): void {
    const employee = this.employee();
    if (!employee) return;

    this.dialog
      .open(ConfirmDialogComponent, {
        data: { title: 'Terminate employee', message: `Terminate ${employee.fullName}? This cannot be undone from this screen.`, confirmLabel: 'Terminate', destructive: true },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.employeesService.terminate(employee.id, { terminationDate: new Date().toISOString().slice(0, 10) }).subscribe((updated) => {
          this.employee.set(updated);
          this.form.patchValue({ employmentStatus: updated.employmentStatus });
        });
      });
  }

  private load(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.isLoading.set(true);
    this.employeesService.getById(id).subscribe({
      next: (employee) => {
        this.employee.set(employee);
        this.form.patchValue({
          jobTitle: employee.jobTitle,
          departmentId: employee.departmentId,
          managerId: employee.managerId,
          employmentType: employee.employmentType,
          workMode: employee.workMode,
          employmentStatus: employee.employmentStatus,
          workEmail: employee.workEmail,
          baseSalary: employee.baseSalary,
          salaryCurrency: employee.salaryCurrency,
        });
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
