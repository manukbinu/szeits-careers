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
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { EmployeeListItem } from '../../employees/employee.model';
import { EmployeesService } from '../../employees/employees.service';
import { DepartmentFormDialogComponent } from '../department-form-dialog/department-form-dialog.component';
import { DepartmentsService } from '../departments.service';
import { Department } from '../department.model';

@Component({
  selector: 'sz-department-list',
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    MatTableModule,
    HasPermissionDirective,
  ],
  templateUrl: './department-list.component.html',
  styleUrl: './department-list.component.scss',
})
export class DepartmentListComponent implements OnInit {
  private readonly departmentsService = inject(DepartmentsService);
  private readonly employeesService = inject(EmployeesService);
  private readonly dialog = inject(MatDialog);
  protected readonly deleteErrorMessage = signal<string | null>(null);

  protected readonly displayedColumns = ['name', 'description', 'managerEmployeeName', 'status', 'actions'];

  protected readonly form = new FormGroup({
    name: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(150)] }),
    description: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(1000)] }),
    managerEmployeeId: new FormControl<number | null>(null),
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly departments = signal<Department[]>([]);
  protected readonly employees = signal<EmployeeListItem[]>([]);
  protected readonly isLoading = signal(true);

  protected readonly editingDepartmentId = signal<number | null>(null);
  protected readonly managerEditControl = new FormControl<number | null>(null);

  ngOnInit(): void {
    this.load();
    this.employeesService.getAll().subscribe((employees) => this.employees.set(employees));
  }

  cancel(): void {
    this.form.reset();
    this.errorMessage.set(null);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const { name, description, managerEmployeeId } = this.form.getRawValue();
    this.departmentsService.create({ name, description: description || null, managerEmployeeId }).subscribe({
      next: () => {
        this.isSubmitting.set(false);
        this.form.reset();
        this.load();
      },
      error: (error: unknown) => {
        this.isSubmitting.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'Could not create the department.');
      },
    });
  }

  toggleActive(department: Department): void {
    const request$ = department.isActive
      ? this.departmentsService.deactivate(department.id)
      : this.departmentsService.reactivate(department.id);
    request$.subscribe(() => this.load());
  }

  startEditManager(department: Department): void {
    this.editingDepartmentId.set(department.id);
    this.managerEditControl.setValue(department.managerEmployeeId);
  }

  cancelEditManager(): void {
    this.editingDepartmentId.set(null);
  }

  saveManager(department: Department): void {
    this.departmentsService
      .update(department.id, { name: department.name, description: department.description, managerEmployeeId: this.managerEditControl.value })
      .subscribe(() => {
        this.editingDepartmentId.set(null);
        this.load();
      });
  }

  editDepartment(department: Department): void {
    this.dialog
      .open(DepartmentFormDialogComponent, { data: { department, employees: this.employees() } })
      .afterClosed()
      .subscribe((updated) => {
        if (updated) this.load();
      });
  }

  deleteDepartment(department: Department): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: { title: 'Delete department', message: `Delete ${department.name}? This cannot be undone.`, confirmLabel: 'Delete', destructive: true },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.deleteErrorMessage.set(null);
        this.departmentsService.delete(department.id).subscribe({
          next: () => this.load(),
          error: (error: unknown) => {
            const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
            this.deleteErrorMessage.set(problem?.title ?? 'Could not delete the department.');
          },
        });
      });
  }

  private load(): void {
    this.isLoading.set(true);
    this.departmentsService.getAll(true).subscribe({
      next: (departments) => {
        this.departments.set(departments);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
