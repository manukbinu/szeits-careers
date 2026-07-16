import { HttpErrorResponse } from '@angular/common/http';
import { CdkDragDrop, DragDropModule, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { RouterLink } from '@angular/router';
import { APPLICATION_PIPELINE_STATUSES, ApplicationStatus, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { VacanciesService } from '../../vacancies/vacancies.service';
import { VacancyListItem } from '../../vacancies/vacancy.model';
import { ApplicationsService } from '../applications.service';
import { ApplicationListItem } from '../application.model';

@Component({
  selector: 'sz-pipeline-board',
  imports: [ReactiveFormsModule, DragDropModule, MatFormFieldModule, MatProgressSpinnerModule, MatSelectModule, RouterLink],
  templateUrl: './pipeline-board.component.html',
  styleUrl: './pipeline-board.component.scss',
})
export class PipelineBoardComponent implements OnInit {
  private readonly applicationsService = inject(ApplicationsService);
  private readonly vacanciesService = inject(VacanciesService);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly columns = APPLICATION_PIPELINE_STATUSES;
  protected readonly vacancies = signal<VacancyListItem[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly vacancyFilter = new FormControl<number | null>(null);

  private readonly applications = signal<ApplicationListItem[]>([]);

  protected readonly boardColumns = computed(() => {
    const apps = this.applications();
    return this.columns.map((status) => ({ status, applications: apps.filter((a) => a.status === status) }));
  });

  ngOnInit(): void {
    this.vacanciesService.getAll({}, 1, 200).subscribe((result) => this.vacancies.set(result.items));
    this.load();
    this.vacancyFilter.valueChanges.subscribe(() => this.load());
  }

  connectedColumnIds(): string[] {
    return this.columns.map((c) => `column-${c}`);
  }

  onDrop(event: CdkDragDrop<ApplicationListItem[]>, targetStatus: ApplicationStatus): void {
    if (event.previousContainer === event.container) {
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
      return;
    }

    const application = event.previousContainer.data[event.previousIndex];
    transferArrayItem(event.previousContainer.data, event.container.data, event.previousIndex, event.currentIndex);

    this.errorMessage.set(null);
    this.applicationsService.updateStatus(application.id, { newStatus: targetStatus }).subscribe({
      next: () => this.load(),
      error: (error: unknown) => {
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'That move is not allowed.');
        this.load(); // revert to server truth
      },
    });
  }

  private load(): void {
    this.isLoading.set(true);
    this.applicationsService.getPipeline(this.vacancyFilter.value ?? undefined).subscribe({
      next: (result) => {
        this.applications.set(result.items);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
