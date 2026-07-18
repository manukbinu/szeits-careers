import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, input, output, signal } from '@angular/core';
import { FormArray, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { WORK_AUTHORIZATION_STATUSES } from '../candidate.model';
import { humanizeEnum, WORK_MODES } from '../../../core/models/enums';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { SelectedSkill, SkillPickerComponent } from '../../../shared/ui/skill-picker/skill-picker.component';
import { CandidatesService } from '../candidates.service';
import { CandidateLanguage, CandidateProfile, CandidateProject, Certification, Education, Experience, UpdateCandidateProfileRequest } from '../candidate.model';

export type ProfileFormMode = 'onboarding' | 'self' | 'staff';

@Component({
  selector: 'sz-profile-form',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatCheckboxModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatSelectModule,
    SkillPickerComponent,
  ],
  templateUrl: './profile-form.component.html',
  styleUrl: './profile-form.component.scss',
})
export class ProfileFormComponent implements OnInit {
  private readonly candidatesService = inject(CandidatesService);

  readonly mode = input<ProfileFormMode>('self');
  readonly candidateId = input<number | null>(null);
  readonly initialProfile = input<CandidateProfile | null>(null);

  readonly saved = output<CandidateProfile>();

  protected readonly humanizeEnum = humanizeEnum;
  protected readonly workModes = WORK_MODES;
  protected readonly workAuthorizationStatuses = WORK_AUTHORIZATION_STATUSES;
  protected readonly isLoading = signal(true);
  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly skills = signal<SelectedSkill[]>([]);

  protected readonly form = new FormGroup({
    currentJobTitle: new FormControl(''),
    currentCompany: new FormControl(''),
    yearsOfExperience: new FormControl<number | null>(null),
    city: new FormControl(''),
    stateProvince: new FormControl(''),
    address: new FormControl(''),
    preferredLocation: new FormControl(''),
    employmentPreference: new FormControl<string | null>(null),
    workAuthorizationStatus: new FormControl<string | null>(null),
    workAuthorizationDetails: new FormControl(''),
    linkedInUrl: new FormControl(''),
    portfolioUrl: new FormControl(''),
    currentSalary: new FormControl<number | null>(null),
    expectedSalary: new FormControl<number | null>(null),
    salaryCurrency: new FormControl('AED'),
    noticePeriodDays: new FormControl<number | null>(null),
    summary: new FormControl(''),
    education: new FormArray<FormGroup>([]),
    experience: new FormArray<FormGroup>([]),
    certifications: new FormArray<FormGroup>([]),
    languages: new FormArray<FormGroup>([]),
    projects: new FormArray<FormGroup>([]),
  });

  get education(): FormArray<FormGroup> {
    return this.form.controls.education;
  }
  get experience(): FormArray<FormGroup> {
    return this.form.controls.experience;
  }
  get certifications(): FormArray<FormGroup> {
    return this.form.controls.certifications;
  }
  get languages(): FormArray<FormGroup> {
    return this.form.controls.languages;
  }
  get projects(): FormArray<FormGroup> {
    return this.form.controls.projects;
  }

  ngOnInit(): void {
    this.loadProfile();
  }

  cancel(): void {
    this.errorMessage.set(null);
    this.loadProfile();
  }

  private loadProfile(): void {
    const preset = this.initialProfile();
    if (preset) {
      this.applyProfile(preset);
      this.isLoading.set(false);
      return;
    }

    this.isLoading.set(true);
    const request$ = this.mode() === 'staff' ? this.candidatesService.getById(this.candidateId()!) : this.candidatesService.getMyProfile();
    request$.subscribe({
      next: (profile) => {
        this.applyProfile(profile);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  addEducation(): void {
    this.education.push(
      new FormGroup({
        institutionName: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        degree: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        fieldOfStudy: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        startDate: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        endDate: new FormControl(''),
        gradeOrGpa: new FormControl(''),
      }),
    );
  }

  addExperience(): void {
    this.experience.push(
      new FormGroup({
        companyName: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        jobTitle: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        startDate: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        endDate: new FormControl(''),
        isCurrent: new FormControl(false, { nonNullable: true }),
        description: new FormControl(''),
        location: new FormControl(''),
      }),
    );
  }

  addCertification(): void {
    this.certifications.push(
      new FormGroup({
        name: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        issuingOrganization: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        issueDate: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        expiryDate: new FormControl(''),
        credentialId: new FormControl(''),
        credentialUrl: new FormControl(''),
      }),
    );
  }

  addLanguage(): void {
    this.languages.push(
      new FormGroup({
        languageName: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        proficiencyLevel: new FormControl<string | null>(null),
      }),
    );
  }

  addProject(): void {
    this.projects.push(
      new FormGroup({
        projectName: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
        description: new FormControl(''),
        technologiesUsed: new FormControl(''),
        projectUrl: new FormControl(''),
        startDate: new FormControl(''),
        endDate: new FormControl(''),
      }),
    );
  }

  removeAt(array: FormArray, index: number): void {
    array.removeAt(index);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);

    const raw = this.form.getRawValue();
    const request: UpdateCandidateProfileRequest = {
      countryId: null,
      nationalityCountryId: null,
      phoneCountryCode: null,
      stateProvince: raw.stateProvince || null,
      city: raw.city || null,
      address: raw.address || null,
      timeZoneId: null,
      workAuthorizationStatus: (raw.workAuthorizationStatus as UpdateCandidateProfileRequest['workAuthorizationStatus']) ?? null,
      workAuthorizationDetails: raw.workAuthorizationDetails || null,
      currentJobTitle: raw.currentJobTitle || null,
      currentCompany: raw.currentCompany || null,
      yearsOfExperience: raw.yearsOfExperience,
      preferredLocation: raw.preferredLocation || null,
      employmentPreference: raw.employmentPreference,
      linkedInUrl: raw.linkedInUrl || null,
      portfolioUrl: raw.portfolioUrl || null,
      currentSalary: raw.currentSalary,
      expectedSalary: raw.expectedSalary,
      salaryCurrency: raw.salaryCurrency || null,
      noticePeriodDays: raw.noticePeriodDays,
      summary: raw.summary || null,
      education: (raw.education as Education[]).map((e) => ({ ...e, endDate: e.endDate || null, gradeOrGpa: e.gradeOrGpa || null })),
      experience: (raw.experience as Experience[]).map((e) => ({ ...e, endDate: e.endDate || null, description: e.description || null, location: e.location || null })),
      certifications: (raw.certifications as Certification[]).map((c) => ({
        ...c,
        expiryDate: c.expiryDate || null,
        credentialId: c.credentialId || null,
        credentialUrl: c.credentialUrl || null,
      })),
      languages: (raw.languages as CandidateLanguage[]).map((l) => ({
        ...l,
        proficiencyLevel: l.proficiencyLevel as UpdateCandidateProfileRequest['languages'][number]['proficiencyLevel'],
      })),
      projects: (raw.projects as CandidateProject[]).map((p) => ({
        ...p,
        description: p.description || null,
        technologiesUsed: p.technologiesUsed || null,
        projectUrl: p.projectUrl || null,
        startDate: p.startDate || null,
        endDate: p.endDate || null,
      })),
      skills: this.skills().map((s) => ({ skillId: s.skillId, proficiencyLevel: null, yearsOfExperience: null })),
    };

    const request$ =
      this.mode() === 'staff' ? this.candidatesService.update(this.candidateId()!, request) : this.candidatesService.updateMyProfile(request);

    request$.subscribe({
      next: (profile) => {
        this.isSubmitting.set(false);
        this.saved.emit(profile);
      },
      error: (error: unknown) => {
        this.isSubmitting.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'Could not save the profile.');
      },
    });
  }

  private applyProfile(profile: CandidateProfile): void {
    this.form.patchValue({
      currentJobTitle: profile.currentJobTitle ?? '',
      currentCompany: profile.currentCompany ?? '',
      yearsOfExperience: profile.yearsOfExperience,
      city: profile.city ?? '',
      stateProvince: profile.stateProvince ?? '',
      address: profile.address ?? '',
      preferredLocation: profile.preferredLocation ?? '',
      employmentPreference: profile.employmentPreference,
      workAuthorizationStatus: profile.workAuthorizationStatus,
      workAuthorizationDetails: profile.workAuthorizationDetails ?? '',
      linkedInUrl: profile.linkedInUrl ?? '',
      portfolioUrl: profile.portfolioUrl ?? '',
      currentSalary: profile.currentSalary,
      expectedSalary: profile.expectedSalary,
      salaryCurrency: profile.salaryCurrency ?? 'AED',
      noticePeriodDays: profile.noticePeriodDays,
      summary: profile.summary ?? '',
    });

    this.education.clear();
    profile.education.forEach(() => this.addEducation());
    this.education.patchValue(profile.education.map((e) => ({ ...e, endDate: e.endDate ?? '', gradeOrGpa: e.gradeOrGpa ?? '' })));

    this.experience.clear();
    profile.experience.forEach(() => this.addExperience());
    this.experience.patchValue(profile.experience.map((e) => ({ ...e, endDate: e.endDate ?? '', description: e.description ?? '', location: e.location ?? '' })));

    this.certifications.clear();
    profile.certifications.forEach(() => this.addCertification());
    this.certifications.patchValue(
      profile.certifications.map((c) => ({ ...c, expiryDate: c.expiryDate ?? '', credentialId: c.credentialId ?? '', credentialUrl: c.credentialUrl ?? '' })),
    );

    this.languages.clear();
    profile.languages.forEach(() => this.addLanguage());
    this.languages.patchValue(profile.languages);

    this.projects.clear();
    profile.projects.forEach(() => this.addProject());
    this.projects.patchValue(
      profile.projects.map((p) => ({
        ...p,
        description: p.description ?? '',
        technologiesUsed: p.technologiesUsed ?? '',
        projectUrl: p.projectUrl ?? '',
        startDate: p.startDate ?? '',
        endDate: p.endDate ?? '',
      })),
    );

    this.skills.set(profile.skills.map((s) => ({ skillId: s.skillId, skillName: s.skillName })));
  }
}
