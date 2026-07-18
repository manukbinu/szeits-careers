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
import { PROJECT_STATUSES, ProjectStatus, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { Department } from '../../departments/department.model';
import { DepartmentsService } from '../../departments/departments.service';
import { EmployeeListItem } from '../../employees/employee.model';
import { EmployeesService } from '../../employees/employees.service';
import { ProjectFormDialogComponent } from '../project-form-dialog/project-form-dialog.component';
import { ProjectListItem } from '../project.model';
import { ProjectsService } from '../projects.service';

@Component({
  selector: 'sz-project-list',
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
  templateUrl: './project-list.component.html',
  styleUrl: './project-list.component.scss',
})
export class ProjectListComponent implements OnInit {
  private readonly projectsService = inject(ProjectsService);
  private readonly departmentsService = inject(DepartmentsService);
  private readonly employeesService = inject(EmployeesService);
  private readonly dialog = inject(MatDialog);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly projectStatuses = PROJECT_STATUSES;
  protected readonly displayedColumns = ['name', 'departmentName', 'ownerEmployeeName', 'status', 'actions'];
  protected readonly deleteErrorMessage = signal<string | null>(null);

  protected readonly form = new FormGroup({
    name: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] }),
    description: new FormControl(''),
    departmentId: new FormControl<number | null>(null),
    ownerEmployeeId: new FormControl<number | null>(null),
    status: new FormControl<ProjectStatus>('Planning', { nonNullable: true, validators: [Validators.required] }),
    startDate: new FormControl(''),
    endDate: new FormControl(''),
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly projects = signal<ProjectListItem[]>([]);
  protected readonly departments = signal<Department[]>([]);
  protected readonly employees = signal<EmployeeListItem[]>([]);
  protected readonly isLoading = signal(true);

  ngOnInit(): void {
    this.load();
    this.departmentsService.getAll().subscribe((departments) => this.departments.set(departments));
    this.employeesService.getAll().subscribe((employees) => this.employees.set(employees));
  }

  cancel(): void {
    this.form.reset({ status: 'Planning' });
    this.errorMessage.set(null);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const { name, description, departmentId, ownerEmployeeId, startDate, endDate } = this.form.getRawValue();
    this.projectsService
      .create({
        name,
        description: description || null,
        departmentId,
        ownerEmployeeId,
        startDate: startDate || null,
        endDate: endDate || null,
      })
      .subscribe({
        next: () => {
          this.isSubmitting.set(false);
          this.form.reset({ status: 'Planning' });
          this.load();
        },
        error: (error: unknown) => {
          this.isSubmitting.set(false);
          const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
          this.errorMessage.set(problem?.title ?? 'Could not create the project.');
        },
      });
  }

  editProject(project: ProjectListItem): void {
    this.projectsService.getById(project.id).subscribe((full) => {
      this.dialog
        .open(ProjectFormDialogComponent, { data: { project: full, departments: this.departments(), employees: this.employees() } })
        .afterClosed()
        .subscribe((updated) => {
          if (updated) this.load();
        });
    });
  }

  deleteProject(project: ProjectListItem): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: { title: 'Delete project', message: `Delete ${project.name}? This cannot be undone.`, confirmLabel: 'Delete', destructive: true },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.deleteErrorMessage.set(null);
        this.projectsService.delete(project.id).subscribe({
          next: () => this.load(),
          error: (error: unknown) => {
            const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
            this.deleteErrorMessage.set(problem?.title ?? 'Could not delete the project.');
          },
        });
      });
  }

  private load(): void {
    this.isLoading.set(true);
    this.projectsService.getAll().subscribe({
      next: (projects) => {
        this.projects.set(projects);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
