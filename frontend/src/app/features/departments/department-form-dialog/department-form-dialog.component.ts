import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { EmployeeListItem } from '../../employees/employee.model';
import { Department } from '../department.model';
import { DepartmentsService } from '../departments.service';

export interface DepartmentFormDialogData {
  department: Department;
  employees: EmployeeListItem[];
}

@Component({
  selector: 'sz-department-form-dialog',
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatProgressSpinnerModule, MatSelectModule],
  templateUrl: './department-form-dialog.component.html',
})
export class DepartmentFormDialogComponent {
  private readonly departmentsService = inject(DepartmentsService);
  protected readonly dialogRef = inject(MatDialogRef<DepartmentFormDialogComponent>);
  protected readonly data: DepartmentFormDialogData = inject(MAT_DIALOG_DATA);

  protected readonly isSaving = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly form = new FormGroup({
    name: new FormControl(this.data.department.name, { nonNullable: true, validators: [Validators.required, Validators.maxLength(150)] }),
    description: new FormControl(this.data.department.description ?? '', { nonNullable: true, validators: [Validators.maxLength(1000)] }),
    managerEmployeeId: new FormControl<number | null>(this.data.department.managerEmployeeId),
  });

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set(null);

    const { name, description, managerEmployeeId } = this.form.getRawValue();
    this.departmentsService.update(this.data.department.id, { name, description: description || null, managerEmployeeId }).subscribe({
      next: (department) => this.dialogRef.close(department),
      error: (error: unknown) => {
        this.isSaving.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'Could not save the department.');
      },
    });
  }
}
