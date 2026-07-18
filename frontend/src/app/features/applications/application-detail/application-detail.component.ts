import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { ActivatedRoute } from '@angular/router';
import { ApplicationStatus, INTERVIEW_MODES, ROUND_CATEGORIES, InterviewMode, RoundCategory, humanizeEnum } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { StatusBadgeComponent } from '../../../shared/ui/status-badge/status-badge.component';
import { EmployeeListItem } from '../../employees/employee.model';
import { EmployeesService } from '../../employees/employees.service';
import { Interview } from '../../interviews/interview.model';
import { InterviewsService } from '../../interviews/interviews.service';
import { ApplicationsService } from '../applications.service';
import { Application } from '../application.model';

const NEXT_STATUSES: Record<ApplicationStatus, ApplicationStatus[]> = {
  Applied: ['UnderReview', 'Rejected'],
  UnderReview: ['Shortlisted', 'Rejected'],
  Shortlisted: ['InterviewScheduled', 'Rejected'],
  InterviewScheduled: ['TechnicalRound', 'HRRound', 'Rejected'],
  TechnicalRound: ['HRRound', 'Selected', 'Rejected'],
  HRRound: ['Selected', 'Rejected'],
  Selected: ['OfferReleased', 'Rejected'],
  OfferReleased: ['Joined', 'Rejected'],
  Joined: [],
  Rejected: [],
  Withdrawn: [],
};

@Component({
  selector: 'sz-application-detail',
  imports: [
    DatePipe,
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    StatusBadgeComponent,
  ],
  templateUrl: './application-detail.component.html',
  styleUrl: './application-detail.component.scss',
})
export class ApplicationDetailComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly applicationsService = inject(ApplicationsService);
  private readonly interviewsService = inject(InterviewsService);
  private readonly employeesService = inject(EmployeesService);

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly roundCategories = ROUND_CATEGORIES;
  protected readonly interviewModes = INTERVIEW_MODES;
  protected readonly application = signal<Application | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly isTransitioning = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly rejectionReasonControl = new FormControl('');

  protected readonly interviews = signal<Interview[]>([]);
  protected readonly interviewers = signal<EmployeeListItem[]>([]);
  protected readonly isScheduling = signal(false);
  protected readonly scheduleError = signal<string | null>(null);

  protected readonly scheduleForm = new FormGroup({
    round: new FormControl(1, { nonNullable: true, validators: [Validators.required, Validators.min(1)] }),
    roundCategory: new FormControl<RoundCategory>('Screening', { nonNullable: true, validators: [Validators.required] }),
    mode: new FormControl<InterviewMode>('Video', { nonNullable: true, validators: [Validators.required] }),
    scheduledAtUtc: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    durationMinutes: new FormControl(30, { nonNullable: true, validators: [Validators.required, Validators.min(5)] }),
    locationOrMeetingLink: new FormControl(''),
    primaryInterviewerEmployeeId: new FormControl<number | null>(null, { validators: [Validators.required] }),
  });

  protected get nextStatuses(): ApplicationStatus[] {
    const status = this.application()?.status;
    return status ? NEXT_STATUSES[status] : [];
  }

  ngOnInit(): void {
    this.load();
    this.employeesService.getAll().subscribe((interviewers) => this.interviewers.set(interviewers));
  }

  cancelSchedule(): void {
    this.scheduleForm.reset({ round: 1, roundCategory: 'Screening', mode: 'Video', durationMinutes: 30 });
    this.scheduleError.set(null);
  }

  scheduleInterview(): void {
    const application = this.application();
    if (!application || this.scheduleForm.invalid) {
      this.scheduleForm.markAllAsTouched();
      return;
    }

    this.isScheduling.set(true);
    this.scheduleError.set(null);

    const { round, roundCategory, mode, scheduledAtUtc, durationMinutes, locationOrMeetingLink, primaryInterviewerEmployeeId } =
      this.scheduleForm.getRawValue();
    this.interviewsService
      .schedule({
        jobApplicationId: application.id,
        round,
        roundCategory,
        mode,
        scheduledAtUtc: new Date(scheduledAtUtc).toISOString(),
        durationMinutes,
        locationOrMeetingLink: locationOrMeetingLink || undefined,
        primaryInterviewerEmployeeId: primaryInterviewerEmployeeId!,
      })
      .subscribe({
        next: () => {
          this.isScheduling.set(false);
          this.scheduleForm.reset({ round: 1, roundCategory: 'Screening', mode: 'Video', durationMinutes: 30 });
          this.loadInterviews(application.id);
          this.applicationsService.getById(application.id).subscribe((updated) => this.application.set(updated));
        },
        error: (error: unknown) => {
          this.isScheduling.set(false);
          const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
          this.scheduleError.set(problem?.title ?? 'Could not schedule the interview.');
        },
      });
  }

  private load(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.isLoading.set(true);
    this.applicationsService.getById(id).subscribe({
      next: (application) => {
        this.application.set(application);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
    this.loadInterviews(id);
  }

  private loadInterviews(jobApplicationId: number): void {
    this.interviewsService.getForApplication(jobApplicationId).subscribe((interviews) => this.interviews.set(interviews));
  }

  moveTo(newStatus: ApplicationStatus): void {
    const application = this.application();
    if (!application) return;

    if (newStatus === 'Rejected' && !this.rejectionReasonControl.value?.trim()) {
      this.errorMessage.set('A rejection reason is required.');
      return;
    }

    this.isTransitioning.set(true);
    this.errorMessage.set(null);

    this.applicationsService.updateStatus(application.id, { newStatus, rejectionReason: this.rejectionReasonControl.value || undefined }).subscribe({
      next: (updated) => {
        this.application.set(updated);
        this.isTransitioning.set(false);
        this.rejectionReasonControl.setValue('');
      },
      error: (error: unknown) => {
        this.isTransitioning.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'That move is not allowed.');
      },
    });
  }
}
