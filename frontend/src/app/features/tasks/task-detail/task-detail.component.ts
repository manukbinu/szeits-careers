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
import { ActivatedRoute } from '@angular/router';
import { SessionStore } from '../../../core/auth/session.store';
import { TASK_PRIORITIES, TASK_STATUSES, TASK_STATUS_TRANSITIONS, TaskItemStatus, TaskPriority, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { FileUploadComponent } from '../../../shared/ui/file-upload/file-upload.component';
import { StatusBadgeComponent } from '../../../shared/ui/status-badge/status-badge.component';
import { EmployeeListItem } from '../../employees/employee.model';
import { EmployeesService } from '../../employees/employees.service';
import { ProjectListItem } from '../../projects/project.model';
import { ProjectsService } from '../../projects/projects.service';
import { DeliverablesService } from '../deliverables.service';
import { Task } from '../task.model';
import { TasksService } from '../tasks.service';

@Component({
  selector: 'sz-task-detail',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatIconModule,
    MatProgressSpinnerModule,
    StatusBadgeComponent,
    HasPermissionDirective,
    FileUploadComponent,
  ],
  templateUrl: './task-detail.component.html',
  styleUrl: './task-detail.component.scss',
})
export class TaskDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly tasksService = inject(TasksService);
  private readonly deliverablesService = inject(DeliverablesService);
  private readonly projectsService = inject(ProjectsService);
  private readonly employeesService = inject(EmployeesService);
  private readonly dialog = inject(MatDialog);

  protected readonly sessionStore = inject(SessionStore);
  protected readonly humanizeEnum = humanizeEnum;
  protected readonly priorities = TASK_PRIORITIES;
  protected readonly allStatuses = TASK_STATUSES;

  protected readonly task = signal<Task | null>(null);
  protected readonly projects = signal<ProjectListItem[]>([]);
  protected readonly employees = signal<EmployeeListItem[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly isSaving = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly statusError = signal<string | null>(null);
  protected readonly commentError = signal<string | null>(null);
  protected readonly deliverableError = signal<string | null>(null);

  protected readonly editForm = new FormGroup({
    title: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] }),
    description: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    expectedOutput: new FormControl(''),
    projectId: new FormControl<number | null>(null),
    assignedToEmployeeId: new FormControl<number | null>(null, { validators: [Validators.required] }),
    priority: new FormControl<TaskPriority>('Medium', { nonNullable: true, validators: [Validators.required] }),
    startDate: new FormControl(''),
    dueDate: new FormControl(''),
    estimatedHours: new FormControl<number | null>(null),
    actualHours: new FormControl<number | null>(null),
  });

  protected readonly deliverableExtensions = ['.pdf', '.docx', '.doc', '.xlsx', '.pptx', '.txt', '.md', '.zip', '.png', '.jpg', '.jpeg'];
  protected readonly deliverableAccept = this.deliverableExtensions.join(',');
  protected readonly deliverableMaxSizeBytes = 20 * 1024 * 1024;

  protected readonly newStatus = new FormControl<TaskItemStatus | null>(null);
  protected readonly progressControl = new FormControl<number>(0, { nonNullable: true });
  protected readonly commentControl = new FormControl('', { nonNullable: true, validators: [Validators.required] });
  protected readonly deliverableDescription = new FormControl('');

  legalNextStatuses(): TaskItemStatus[] {
    const current = this.task()?.status;
    return current ? (TASK_STATUS_TRANSITIONS[current] ?? []) : [];
  }

  ngOnInit(): void {
    if (this.sessionStore.hasPermission('tasks.edit')) {
      this.projectsService.getAll().subscribe((projects) => this.projects.set(projects));
      this.employeesService.getAll().subscribe((employees) => this.employees.set(employees));
    }
    this.load();
  }

  cancelEdits(): void {
    this.errorMessage.set(null);
    this.load();
  }

  saveEdits(): void {
    const task = this.task();
    if (!task || this.editForm.invalid) {
      this.editForm.markAllAsTouched();
      return;
    }

    this.isSaving.set(true);
    this.errorMessage.set(null);

    const { title, description, expectedOutput, projectId, assignedToEmployeeId, priority, startDate, dueDate, estimatedHours, actualHours } =
      this.editForm.getRawValue();
    this.tasksService
      .update(task.id, {
        title,
        description,
        expectedOutput: expectedOutput || null,
        projectId,
        assignedToEmployeeId: assignedToEmployeeId!,
        priority,
        startDate: startDate || null,
        dueDate: dueDate || null,
        estimatedHours,
        actualHours,
      })
      .subscribe({
        next: (updated) => {
          this.isSaving.set(false);
          this.task.set(updated);
        },
        error: (error: unknown) => {
          this.isSaving.set(false);
          const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
          this.errorMessage.set(problem?.title ?? 'Could not save changes.');
        },
      });
  }

  updateStatus(): void {
    const task = this.task();
    const status = this.newStatus.value;
    if (!task || !status) return;

    this.statusError.set(null);
    this.tasksService.updateStatus(task.id, { newStatus: status }).subscribe({
      next: (updated) => {
        this.task.set(updated);
        this.newStatus.reset();
      },
      error: (error: unknown) => {
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.statusError.set(problem?.title ?? 'That status change is not allowed.');
      },
    });
  }

  updateProgress(): void {
    const task = this.task();
    if (!task) return;

    this.tasksService.updateProgress(task.id, { progressPercentage: this.progressControl.value }).subscribe((updated) => this.task.set(updated));
  }

  addComment(): void {
    const task = this.task();
    if (!task || this.commentControl.invalid) return;

    this.commentError.set(null);
    this.tasksService.addComment(task.id, { commentText: this.commentControl.value }).subscribe({
      next: () => {
        this.commentControl.reset('');
        this.load();
      },
      error: (error: unknown) => {
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.commentError.set(problem?.title ?? 'Could not add comment.');
      },
    });
  }

  submitDeliverable(file: File): void {
    const task = this.task();
    if (!task) return;

    this.deliverableError.set(null);
    this.deliverablesService.submit(task.id, file, this.deliverableDescription.value || null).subscribe({
      next: () => {
        this.deliverableDescription.reset('');
        this.load();
      },
      error: (error: unknown) => {
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.deliverableError.set(problem?.title ?? 'Could not submit the deliverable.');
      },
    });
  }

  approveDeliverable(deliverableId: number): void {
    this.dialog
      .open(ConfirmDialogComponent, { data: { title: 'Approve deliverable', message: 'Mark this deliverable as approved?', confirmLabel: 'Approve' } })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.deliverablesService.review(deliverableId, { newStatus: 'Approved' }).subscribe(() => this.load());
      });
  }

  requestRevision(deliverableId: number): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: { title: 'Request revision', message: 'Ask the assignee to revise and resubmit this deliverable?', confirmLabel: 'Request revision', destructive: true },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.deliverablesService.review(deliverableId, { newStatus: 'RevisionRequested' }).subscribe(() => this.load());
      });
  }

  downloadUrl(deliverableId: number): string {
    return this.deliverablesService.downloadUrl(deliverableId);
  }

  private load(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.isLoading.set(true);
    this.tasksService.getById(id).subscribe({
      next: (task) => {
        this.task.set(task);
        this.progressControl.setValue(task.progressPercentage);
        this.editForm.patchValue({
          title: task.title,
          description: task.description,
          expectedOutput: task.expectedOutput,
          projectId: task.projectId,
          assignedToEmployeeId: task.assignedToEmployeeId,
          priority: task.priority,
          startDate: task.startDate,
          dueDate: task.dueDate,
          estimatedHours: task.estimatedHours,
          actualHours: task.actualHours,
        });
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
