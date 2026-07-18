import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { PROJECT_STATUSES, ProjectStatus } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { Department } from '../../departments/department.model';
import { EmployeeListItem } from '../../employees/employee.model';
import { Project } from '../project.model';
import { ProjectsService } from '../projects.service';

export interface ProjectFormDialogData {
  project: Project;
  departments: Department[];
  employees: EmployeeListItem[];
}

@Component({
  selector: 'sz-project-form-dialog',
  imports: [ReactiveFormsModule, MatButtonModule, MatDialogModule, MatFormFieldModule, MatInputModule, MatProgressSpinnerModule, MatSelectModule],
  templateUrl: './project-form-dialog.component.html',
})
export class ProjectFormDialogComponent {
  private readonly projectsService = inject(ProjectsService);
  protected readonly dialogRef = inject(MatDialogRef<ProjectFormDialogComponent>);
  protected readonly data: ProjectFormDialogData = inject(MAT_DIALOG_DATA);

  protected readonly projectStatuses = PROJECT_STATUSES;
  protected readonly isSaving = signal(false);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly form = new FormGroup({
    name: new FormControl(this.data.project.name, { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] }),
    description: new FormControl(this.data.project.description ?? ''),
    departmentId: new FormControl<number | null>(this.data.project.departmentId),
    ownerEmployeeId: new FormControl<number | null>(this.data.project.ownerEmployeeId),
    status: new FormControl<ProjectStatus>(this.data.project.status, { nonNullable: true, validators: [Validators.required] }),
    startDate: new FormControl(this.data.project.startDate ?? ''),
    endDate: new FormControl(this.data.project.endDate ?? ''),
  });

  save(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set(null);

    const { name, description, departmentId, ownerEmployeeId, status, startDate, endDate } = this.form.getRawValue();
    this.projectsService
      .update(this.data.project.id, {
        name,
        description: description || null,
        departmentId,
        ownerEmployeeId,
        status,
        startDate: startDate || null,
        endDate: endDate || null,
      })
      .subscribe({
        next: (project) => this.dialogRef.close(project),
        error: (error: unknown) => {
          this.isSaving.set(false);
          const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
          this.errorMessage.set(problem?.title ?? 'Could not save the project.');
        },
      });
  }
}
