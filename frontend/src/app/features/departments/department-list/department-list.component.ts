import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { EmployeeListItem } from '../../employees/employee.model';
import { EmployeesService } from '../../employees/employees.service';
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
  ],
  templateUrl: './department-list.component.html',
  styleUrl: './department-list.component.scss',
})
export class DepartmentListComponent implements OnInit {
  private readonly departmentsService = inject(DepartmentsService);
  private readonly employeesService = inject(EmployeesService);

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
