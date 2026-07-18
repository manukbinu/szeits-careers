import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatDialog } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { debounceTime } from 'rxjs';
import { ProblemDetails } from '../../../core/models/problem-details.model';
import { HasPermissionDirective } from '../../../shared/directives/has-permission.directive';
import { ConfirmDialogComponent } from '../../../shared/ui/confirm-dialog/confirm-dialog.component';
import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state.component';
import { CandidatesService } from '../candidates.service';
import { CandidateListItem } from '../candidate.model';

@Component({
  selector: 'sz-candidate-search',
  imports: [
    ReactiveFormsModule,
    MatButtonModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatTableModule,
    RouterLink,
    EmptyStateComponent,
    HasPermissionDirective,
  ],
  templateUrl: './candidate-search.component.html',
  styleUrl: './candidate-search.component.scss',
})
export class CandidateSearchComponent implements OnInit {
  private readonly candidatesService = inject(CandidatesService);
  private readonly dialog = inject(MatDialog);

  protected readonly displayedColumns = ['name', 'title', 'experience', 'location', 'standing', 'actions'];
  protected readonly candidates = signal<CandidateListItem[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly deleteErrorMessage = signal<string | null>(null);

  protected readonly filterForm = new FormGroup({
    search: new FormControl(''),
    locationText: new FormControl(''),
    minYearsExperience: new FormControl<number | null>(null),
  });

  ngOnInit(): void {
    this.load();
    this.filterForm.valueChanges.pipe(debounceTime(300)).subscribe(() => this.load());
  }

  deleteCandidate(candidate: CandidateListItem): void {
    this.dialog
      .open(ConfirmDialogComponent, {
        data: {
          title: 'Delete candidate',
          message: `Delete ${candidate.firstName} ${candidate.lastName}? This cannot be undone.`,
          confirmLabel: 'Delete',
          destructive: true,
        },
      })
      .afterClosed()
      .subscribe((confirmed) => {
        if (!confirmed) return;
        this.deleteErrorMessage.set(null);
        this.candidatesService.delete(candidate.id).subscribe({
          next: () => this.load(),
          error: (error: unknown) => {
            const problem = error instanceof HttpErrorResponse ? (error.error as ProblemDetails) : undefined;
            this.deleteErrorMessage.set(problem?.title ?? 'Could not delete the candidate.');
          },
        });
      });
  }

  private load(): void {
    this.isLoading.set(true);
    const raw = this.filterForm.getRawValue();
    this.candidatesService
      .search(
        {
          search: raw.search || undefined,
          locationText: raw.locationText || undefined,
          minYearsExperience: raw.minYearsExperience ?? undefined,
        },
        1,
        50,
      )
      .subscribe({
        next: (result) => {
          this.candidates.set(result.items);
          this.isLoading.set(false);
        },
        error: () => this.isLoading.set(false),
      });
  }
}
