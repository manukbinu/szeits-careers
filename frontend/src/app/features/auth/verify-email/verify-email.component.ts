import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { AuthService } from '../../../core/auth/auth.service';
import { ProblemDetails } from '../../../core/models/problem-details.model';

type VerifyState = 'verifying' | 'succeeded' | 'failed';

@Component({
  selector: 'sz-verify-email',
  imports: [RouterLink, MatButtonModule, MatProgressSpinnerModule],
  templateUrl: './verify-email.component.html',
  styleUrl: './verify-email.component.scss',
})
export class VerifyEmailComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly route = inject(ActivatedRoute);

  protected readonly email = this.route.snapshot.queryParamMap.get('email') ?? '';
  private readonly token = this.route.snapshot.queryParamMap.get('token') ?? '';

  protected readonly state = signal<VerifyState>('verifying');
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly resent = signal(false);

  ngOnInit(): void {
    if (!this.email || !this.token) {
      this.state.set('failed');
      this.errorMessage.set('This verification link is missing required information.');
      return;
    }

    this.authService.verifyEmail({ email: this.email, token: this.token }).subscribe({
      next: () => this.state.set('succeeded'),
      error: (error: unknown) => {
        this.state.set('failed');
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'This verification link is invalid or has expired.');
      },
    });
  }

  resend(): void {
    if (!this.email) return;
    this.authService.resendVerificationEmail({ email: this.email }).subscribe(() => this.resent.set(true));
  }
}
