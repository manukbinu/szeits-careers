import { HttpErrorResponse } from '@angular/common/http';
import { CdkDragDrop, DragDropModule, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { RouterLink } from '@angular/router';
import { TASK_STATUSES, TaskItemStatus, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { TaskListItem } from '../task.model';
import { TasksService } from '../tasks.service';

@Component({
  selector: 'sz-my-tasks-board',
  imports: [DragDropModule, MatProgressSpinnerModule, RouterLink],
  templateUrl: './my-tasks-board.component.html',
  styleUrl: '../task-board/task-board.component.scss',
})
export class MyTasksBoardComponent implements OnInit {
  private readonly tasksService = inject(TasksService);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly columns = TASK_STATUSES;
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);

  private readonly tasks = signal<TaskListItem[]>([]);

  protected readonly boardColumns = computed(() => {
    const items = this.tasks();
    return this.columns.map((status) => ({ status, tasks: items.filter((t) => t.status === status) }));
  });

  ngOnInit(): void {
    this.load();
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

  private load(): void {
    this.isLoading.set(true);
    this.tasksService.getMyBoard().subscribe({
      next: (tasks) => {
        this.tasks.set(tasks);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
