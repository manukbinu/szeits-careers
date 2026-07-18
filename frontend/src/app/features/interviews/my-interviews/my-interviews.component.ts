import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { INTERVIEW_OUTCOMES, InterviewOutcome, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { Interview } from '../interview.model';
import { InterviewsService } from '../interviews.service';

@Component({
  selector: 'sz-my-interviews',
  imports: [DatePipe, ReactiveFormsModule, MatButtonModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatProgressSpinnerModule],
  templateUrl: './my-interviews.component.html',
  styleUrl: './my-interviews.component.scss',
})
export class MyInterviewsComponent implements OnInit {
  private readonly interviewsService = inject(InterviewsService);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly interviewOutcomes = INTERVIEW_OUTCOMES;
  protected readonly interviews = signal<Interview[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly submittingId = signal<number | null>(null);
  protected readonly errorMessage = signal<string | null>(null);

  protected readonly feedbackForm = new FormGroup({
    feedback: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    rating: new FormControl(3, { nonNullable: true, validators: [Validators.required, Validators.min(1), Validators.max(5)] }),
    outcome: new FormControl<InterviewOutcome>('Pending', { nonNullable: true, validators: [Validators.required] }),
  });

  ngOnInit(): void {
    this.load();
  }

  cancelFeedback(): void {
    this.feedbackForm.reset({ rating: 3, outcome: 'Pending' });
    this.errorMessage.set(null);
  }

  submitFeedback(interview: Interview): void {
    if (this.feedbackForm.invalid) {
      this.feedbackForm.markAllAsTouched();
      return;
    }

    this.submittingId.set(interview.id);
    this.errorMessage.set(null);

    this.interviewsService.recordFeedback(interview.id, this.feedbackForm.getRawValue()).subscribe({
      next: () => {
        this.submittingId.set(null);
        this.feedbackForm.reset({ rating: 3, outcome: 'Pending' });
        this.load();
      },
      error: (error: unknown) => {
        this.submittingId.set(null);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'Could not record feedback.');
      },
    });
  }

  private load(): void {
    this.isLoading.set(true);
    this.interviewsService.getMine().subscribe({
      next: (interviews) => {
        this.interviews.set(interviews);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
