import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { DepartmentsService } from '../departments.service';
import { Department } from '../department.model';

@Component({
  selector: 'sz-department-list',
  imports: [ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule, MatTableModule],
  templateUrl: './department-list.component.html',
  styleUrl: './department-list.component.scss',
})
export class DepartmentListComponent implements OnInit {
  private readonly departmentsService = inject(DepartmentsService);

  protected readonly displayedColumns = ['name', 'description', 'status', 'actions'];

  protected readonly form = new FormGroup({
    name: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(150)] }),
    description: new FormControl('', { nonNullable: true, validators: [Validators.maxLength(1000)] }),
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly departments = signal<Department[]>([]);
  protected readonly isLoading = signal(true);

  ngOnInit(): void {
    this.load();
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const { name, description } = this.form.getRawValue();
    this.departmentsService.create({ name, description: description || null }).subscribe({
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
