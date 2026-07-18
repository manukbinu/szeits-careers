import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { AbstractControl, FormControl, FormGroup, ReactiveFormsModule, ValidationErrors, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../../core/auth/auth.service';
import { SessionStore } from '../../core/auth/session.store';
import { ProblemDetails } from '../../core/models/problem-details.model';

function passwordComplexity(control: AbstractControl): ValidationErrors | null {
  const value = (control.value as string) ?? '';
  const valid = value.length >= 8 && /[A-Z]/.test(value) && /[a-z]/.test(value) && /[0-9]/.test(value) && /[^a-zA-Z0-9]/.test(value);
  return valid ? null : { complexity: true };
}

function passwordsMatch(group: AbstractControl): ValidationErrors | null {
  return group.get('newPassword')?.value === group.get('confirmPassword')?.value ? null : { mismatch: true };
}

@Component({
  selector: 'sz-account',
  imports: [ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule],
  templateUrl: './account.component.html',
})
export class AccountComponent {
  private readonly authService = inject(AuthService);
  protected readonly sessionStore = inject(SessionStore);

  private readonly currentUser = this.sessionStore.currentUser();

  protected readonly profileForm = new FormGroup({
    firstName: new FormControl(this.currentUser?.firstName ?? '', { nonNullable: true, validators: [Validators.required] }),
    lastName: new FormControl(this.currentUser?.lastName ?? '', { nonNullable: true, validators: [Validators.required] }),
  });
  protected readonly isSavingProfile = signal(false);
  protected readonly profileErrorMessage = signal<string | null>(null);
  protected readonly profileSavedMessage = signal<string | null>(null);

  protected readonly passwordForm = new FormGroup(
    {
      currentPassword: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
      newPassword: new FormControl('', { nonNullable: true, validators: [Validators.required, passwordComplexity] }),
      confirmPassword: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
    },
    { validators: passwordsMatch },
  );
  protected readonly isSavingPassword = signal(false);
  protected readonly passwordErrorMessage = signal<string | null>(null);
  protected readonly passwordSavedMessage = signal<string | null>(null);
  protected readonly hideCurrentPassword = signal(true);
  protected readonly hideNewPassword = signal(true);

  saveProfile(): void {
    if (this.profileForm.invalid) {
      this.profileForm.markAllAsTouched();
      return;
    }

    this.isSavingProfile.set(true);
    this.profileErrorMessage.set(null);
    this.profileSavedMessage.set(null);

    this.authService.updateProfile(this.profileForm.getRawValue()).subscribe({
      next: () => {
        this.isSavingProfile.set(false);
        this.profileSavedMessage.set('Profile updated.');
        setTimeout(() => this.profileSavedMessage.set(null), 3000);
      },
      error: (error: unknown) => {
        this.isSavingProfile.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.profileErrorMessage.set(problem?.title ?? 'Could not update your profile.');
      },
    });
  }

  changePassword(): void {
    if (this.passwordForm.invalid) {
      this.passwordForm.markAllAsTouched();
      return;
    }

    this.isSavingPassword.set(true);
    this.passwordErrorMessage.set(null);
    this.passwordSavedMessage.set(null);

    const { currentPassword, newPassword } = this.passwordForm.getRawValue();
    this.authService.changePassword({ currentPassword, newPassword }).subscribe({
      next: () => {
        this.isSavingPassword.set(false);
        this.passwordSavedMessage.set('Password changed.');
        this.passwordForm.reset();
        setTimeout(() => this.passwordSavedMessage.set(null), 3000);
      },
      error: (error: unknown) => {
        this.isSavingPassword.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.passwordErrorMessage.set(problem?.errorCode === 'INVALID_CREDENTIALS' ? 'Current password is incorrect.' : (problem?.title ?? 'Could not change your password.'));
      },
    });
  }
}
