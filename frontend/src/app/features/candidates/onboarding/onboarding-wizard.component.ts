import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { Router } from '@angular/router';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { SessionStore } from '../../../core/auth/session.store';
import { FileUploadComponent } from '../../../shared/ui/file-upload/file-upload.component';
import { CandidatesService } from '../candidates.service';
import { CandidateProfile } from '../candidate.model';
import { ProfileFormComponent } from '../profile-form/profile-form.component';

/** Mandatory post-login step for candidates: upload -> parse -> review/edit -> confirm. The
 * candidate dashboard is unreachable until this reaches ManuallyReviewed (see
 * candidateOnboardingCompleteGuard). Reuses ProfileFormComponent for the review step — the same
 * PUT /candidates/me/profile endpoint used for all later self-edits. */
@Component({
  selector: 'sz-onboarding-wizard',
  imports: [FileUploadComponent, ProfileFormComponent, MatProgressSpinnerModule],
  templateUrl: './onboarding-wizard.component.html',
  styleUrl: './onboarding-wizard.component.scss',
})
export class OnboardingWizardComponent {
  private readonly candidatesService = inject(CandidatesService);
  private readonly router = inject(Router);
  private readonly sessionStore = inject(SessionStore);

  protected readonly isUploading = signal(false);
  protected readonly uploadError = signal<string | null>(null);
  protected readonly parsedProfile = signal<CandidateProfile | null>(null);

  onFileSelected(file: File): void {
    this.isUploading.set(true);
    this.uploadError.set(null);

    this.candidatesService.uploadMyResume(file).subscribe({
      next: (profile) => {
        this.isUploading.set(false);
        this.parsedProfile.set(profile);
      },
      error: (error: unknown) => {
        this.isUploading.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.uploadError.set(problem?.title ?? 'Could not process that resume.');
      },
    });
  }

  skipUpload(): void {
    this.parsedProfile.set({
      id: 0,
      firstName: '',
      lastName: '',
      email: '',
      countryId: null,
      countryName: null,
      nationalityCountryId: null,
      nationalityCountryName: null,
      phoneCountryCode: null,
      stateProvince: null,
      city: null,
      address: null,
      timeZoneId: null,
      timeZoneDisplayName: null,
      workAuthorizationStatus: null,
      workAuthorizationDetails: null,
      currentJobTitle: null,
      currentCompany: null,
      yearsOfExperience: null,
      preferredLocation: null,
      employmentPreference: null,
      linkedInUrl: null,
      portfolioUrl: null,
      currentSalary: null,
      expectedSalary: null,
      salaryCurrency: 'AED',
      noticePeriodDays: null,
      resumeFileName: null,
      resumeUploadedAt: null,
      resumeParseStatus: 'NotUploaded',
      summary: null,
      standing: 'Active',
      education: [],
      experience: [],
      certifications: [],
      languages: [],
      projects: [],
      skills: [],
    });
  }

  onProfileSaved(): void {
    // The saved profile's ResumeParseStatus is now ManuallyReviewed server-side; re-fetch /me so
    // SessionStore.currentUser() reflects it and the onboarding guard lets the dashboard through.
    this.sessionStore.updateResumeParseStatus('ManuallyReviewed');
    this.router.navigateByUrl('/candidate');
  }
}
