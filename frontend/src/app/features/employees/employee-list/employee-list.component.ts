import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { EmploymentType, WorkMode, EMPLOYMENT_TYPES, WORK_MODES, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { Department } from '../../departments/department.model';
import { DepartmentsService } from '../../departments/departments.service';
import { EmployeeListItem } from '../employee.model';
import { EmployeesService } from '../employees.service';

@Component({
  selector: 'sz-employee-list',
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTableModule,
    RouterLink,
    HasPermissionDirective,
  ],
  templateUrl: './employee-list.component.html',
  styleUrl: './employee-list.component.scss',
})
export class EmployeeListComponent implements OnInit {
  private readonly employeesService = inject(EmployeesService);
  private readonly departmentsService = inject(DepartmentsService);
  private readonly dialog = inject(MatDialog);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly employmentTypes = EMPLOYMENT_TYPES;
  protected readonly workModes = WORK_MODES;
  protected readonly displayedColumns = ['employeeCode', 'fullName', 'jobTitle', 'departmentName', 'employmentStatus', 'actions'];
  protected readonly deleteErrorMessage = signal<string | null>(null);

  protected readonly form = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    firstName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
    lastName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
    departmentId: new FormControl<number | null>(null, { validators: [Validators.required] }),
    jobTitle: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(150)] }),
    employmentType: new FormControl<EmploymentType>('FullTime', { nonNullable: true, validators: [Validators.required] }),
    workMode: new FormControl<WorkMode>('OnSite', { nonNullable: true, validators: [Validators.required] }),
    hireDate: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly employees = signal<EmployeeListItem[]>([]);
  protected readonly departments = signal<Department[]>([]);
  protected readonly isLoading = signal(true);

  ngOnInit(): void {
    this.load();
    this.departmentsService.getAll().subscribe((departments) => this.departments.set(departments));
  }

  cancel(): void {
    this.form.reset({ employmentType: 'FullTime', workMode: 'OnSite' });
    this.errorMessage.set(null);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const { email, firstName, lastName, departmentId, jobTitle, employmentType, workMode, hireDate } = this.form.getRawValue();
    this.employeesService
      .directAdd({ email, firstName, lastName, departmentId: departmentId!, jobTitle, employmentType, workMode, hireDate })
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.form.reset({ employmentType: 'FullTime', workMode: 'OnSite' });
          this.load();
        },
        error: (error: unknown) => {
          this.isSubmitting.set(false);
          const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
          this.errorMessage.set(problem?.title ?? 'Could not add the employee.');
        },
      });
  }

  deleteEmployee(employee: EmployeeListItem): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: { title: 'Delete employee', message: `Delete ${employee.fullName}? This cannot be undone.`, confirmLabel: 'Delete', destructive: true },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.deleteErrorMessage.set(null);
        this.employeesService.delete(employee.id).subscribe({
          next: () => this.load(),
          error: (error: unknown) => {
            const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
            this.deleteErrorMessage.set(problem?.title ?? 'Could not delete the employee.');
          },
        });
      });
  }

  private load(): void {
    this.isLoading.set(true);
    this.employeesService.getAll().subscribe({
      next: (employees) => {
        this.employees.set(employees);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
