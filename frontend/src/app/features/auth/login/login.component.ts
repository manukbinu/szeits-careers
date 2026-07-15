import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormControl, FormGroup, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { getDashboardRouteForRoles } from '../../../core/auth/role-names';
import { ProblemDetails } from '../../../core/models/problem-details.model';

@Component({
  selector: 'sz-login',
  imports: [ReactiveFormsModule, RouterLink, MatFormFieldModule, MatInputModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss',
})
export class LoginComponent {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly form = new FormGroup({
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    password: new FormControl('', { nonNullable: true, validators: [Validators.required] }),
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly showResendVerification = signal(false);
  protected readonly hidePassword = signal(true);

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.showResendVerification.set(false);

    this.authService.login(this.form.getRawValue()).subscribe({
      next: (response) => {
        this.router.navigateByUrl(getDashboardRouteForRoles(response.user.roles));
      },
      error: (error: unknown) => {
        this.isSubmitting.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;

        if (problem?.errorCode === 'EMAIL_NOT_VERIFIED') {
          this.errorMessage.set('Please verify your email before logging in.');
          this.showResendVerification.set(true);
        } else if (problem?.errorCode === 'ACCOUNT_INACTIVE') {
          this.errorMessage.set('This account has been deactivated. Contact your administrator.');
        } else {
          this.errorMessage.set(problem?.title ?? 'Invalid email or password.');
        }
      },
    });
  }
}
