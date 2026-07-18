import { HttpErrorResponse } from '@angular/common/http';
import { CdkDragDrop, DragDropModule, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { RouterLink } from '@angular/router';
import { TASK_PRIORITIES, TASK_STATUSES, TaskItemStatus, TaskPriority, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { EmployeeListItem } from '../../employees/employee.model';
import { EmployeesService } from '../../employees/employees.service';
import { ProjectListItem } from '../../projects/project.model';
import { ProjectsService } from '../../projects/projects.service';
import { TaskListItem } from '../task.model';
import { TasksService } from '../tasks.service';

@Component({
  selector: 'sz-task-board',
  imports: [
    ReactiveFormsModule,
    DragDropModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatProgressSpinnerModule,
    RouterLink,
    HasPermissionDirective,
  ],
  templateUrl: './task-board.component.html',
  styleUrl: './task-board.component.scss',
})
export class TaskBoardComponent implements OnInit {
  private readonly tasksService = inject(TasksService);
  private readonly projectsService = inject(ProjectsService);
  private readonly employeesService = inject(EmployeesService);
  private readonly dialog = inject(MatDialog);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly columns = TASK_STATUSES;
  protected readonly priorities = TASK_PRIORITIES;
  protected readonly projects = signal<ProjectListItem[]>([]);
  protected readonly employees = signal<EmployeeListItem[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly projectFilter = new FormControl<number | null>(null);
  protected readonly assigneeFilter = new FormControl<number | null>(null);

  protected readonly isCreating = signal(false);
  protected readonly createError = signal<string | null>(null);
  protected readonly createForm = new FormGroup({
    title: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(200)] }),
    description: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    projectId: new FormControl<number | null>(null),
    assignedToEmployeeId: new FormControl<number | null>(null, { validators: [Validators.required] }),
    priority: new FormControl<TaskPriority>('Medium', { nonNullable: true, validators: [Validators.required] }),
    dueDate: new FormControl(''),
  });

  private readonly tasks = signal<TaskListItem[]>([]);

  protected readonly boardColumns = computed(() => {
    const items = this.tasks();
    return this.columns.map((status) => ({ status, tasks: items.filter((t) => t.status === status) }));
  });

  ngOnInit(): void {
    this.projectsService.getAll().subscribe((projects) => this.projects.set(projects));
    this.employeesService.getAll().subscribe((employees) => this.employees.set(employees));
    this.load();
    this.projectFilter.valueChanges.subscribe(() => this.load());
    this.assigneeFilter.valueChanges.subscribe(() => this.load());
  }

  connectedColumnIds(): string[] {
    return this.columns.map((c) => `column-${c}`);
  }

  onDrop(event: CdkDragDrop<TaskListItem[]>, targetStatus: TaskItemStatus): void {
    if (event.previousContainer === event.container) {
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
      return;
    }

    const task = event.previousContainer.data[event.previousIndex];
    transferArrayItem(event.previousContainer.data, event.container.data, event.previousIndex, event.currentIndex);

    this.errorMessage.set(null);
    this.tasksService.updateStatus(task.id, { newStatus: targetStatus }).subscribe({
      next: () => this.load(),
      error: (error: unknown) => {
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'That move is not allowed.');
        this.load();
      },
    });
  }

  cancelCreate(): void {
    this.createForm.reset({ priority: 'Medium' });
    this.createError.set(null);
  }

  createTask(): void {
    if (this.createForm.invalid) {
      this.createForm.markAllAsTouched();
      return;
    }

    this.isCreating.set(true);
    this.createError.set(null);

    const { title, description, projectId, assignedToEmployeeId, priority, dueDate } = this.createForm.getRawValue();
    this.tasksService
      .create({
        title,
        description,
        projectId,
        assignedToEmployeeId: assignedToEmployeeId!,
        priority,
        dueDate: dueDate || null,
      })
      .subscribe({
        next: () => {
          this.isCreating.set(false);
          this.createForm.reset({ priority: 'Medium' });
          this.load();
        },
        error: (error: unknown) => {
          this.isCreating.set(false);
          const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
          this.createError.set(problem?.title ?? 'Could not create the task.');
        },
      });
  }

  deleteTask(event: Event, task: TaskListItem): void {
    event.preventDefault();
    event.stopPropagation();

    this.dialog
      .open(ConfirmDialogComponent, {
        data: { title: 'Delete task', message: `Delete "${task.title}"? This cannot be undone.`, confirmLabel: 'Delete', destructive: true },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.errorMessage.set(null);
        this.tasksService.delete(task.id).subscribe({
          next: () => this.load(),
          error: (error: unknown) => {
            const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
            this.errorMessage.set(problem?.title ?? 'Could not delete the task.');
          },
        });
      });
  }

  private load(): void {
    this.isLoading.set(true);
    this.tasksService
      .getBoard({ projectId: this.projectFilter.value ?? undefined, assignedToEmployeeId: this.assigneeFilter.value ?? undefined })
      .subscribe({
        next: (tasks) => {
          this.tasks.set(tasks);
          this.isLoading.set(false);
        },
        error: () => this.isLoading.set(false),
      });
  }
}
