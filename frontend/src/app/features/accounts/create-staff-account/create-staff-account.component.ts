import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSelectModule } from '@angular/material/select';
import { MatTableModule } from '@angular/material/table';
import { RoleNames } from '../../../core/auth/role-names';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { AccountsService } from '../accounts.service';
import { StaffAccount } from '../staff-account.model';

@Component({
  selector: 'sz-create-staff-account',
  imports: [ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatButtonModule, MatIconModule, MatProgressSpinnerModule, MatTableModule],
  templateUrl: './create-staff-account.component.html',
  styleUrl: './create-staff-account.component.scss',
})
export class CreateStaffAccountComponent implements OnInit {
  private readonly accountsService = inject(AccountsService);

  protected readonly staffRoles = [RoleNames.HR, RoleNames.Admin];
  protected readonly displayedColumns = ['name', 'email', 'role', 'status', 'actions'];

  protected readonly form = new FormGroup({
    firstName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
    lastName: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.maxLength(100)] }),
    email: new FormControl('', { nonNullable: true, validators: [Validators.required, Validators.email] }),
    role: new FormControl<string>(RoleNames.HR, { nonNullable: true, validators: [Validators.required] }),
  });

  protected readonly isSubmitting = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly successMessage = signal<string | null>(null);
  protected readonly accounts = signal<StaffAccount[]>([]);
  protected readonly isLoadingAccounts = signal(true);

  ngOnInit(): void {
    this.loadAccounts();
  }

  cancel(): void {
    this.form.reset({ role: RoleNames.HR });
    this.errorMessage.set(null);
    this.successMessage.set(null);
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);
    this.errorMessage.set(null);
    this.successMessage.set(null);

    this.accountsService.create(this.form.getRawValue()).subscribe({
      next: (account) => {
        this.isSubmitting.set(false);
        this.successMessage.set(`${account.firstName} ${account.lastName} was created and emailed a set-password link.`);
        this.form.reset({ role: RoleNames.HR });
        this.loadAccounts();
      },
      error: (error: unknown) => {
        this.isSubmitting.set(false);
        const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
        this.errorMessage.set(problem?.title ?? 'Could not create the account.');
      },
    });
  }

  toggleActive(account: StaffAccount): void {
    const request$ = account.isActive ? this.accountsService.deactivate(account.id) : this.accountsService.reactivate(account.id);
    request$.subscribe(() => this.loadAccounts());
  }

  private loadAccounts(): void {
    this.isLoadingAccounts.set(true);
    this.accountsService.getAll().subscribe({
      next: (accounts) => {
        this.accounts.set(accounts);
        this.isLoadingAccounts.set(false);
      },
      error: () => this.isLoadingAccounts.set(false),
    });
  }
}
