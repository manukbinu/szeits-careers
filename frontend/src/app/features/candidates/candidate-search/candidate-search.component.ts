import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { RouterLink } from '@angular/router';
import { debounceTime } from 'rxjs';
import { EmptyStateComponent } from '../../../shared/ui/empty-state/empty-state.component';
import { CandidatesService } from '../candidates.service';
import { CandidateListItem } from '../candidate.model';

@Component({
  selector: 'sz-candidate-search',
  imports: [ReactiveFormsModule, MatFormFieldModule, MatInputModule, MatProgressSpinnerModule, MatTableModule, RouterLink, EmptyStateComponent],
  templateUrl: './candidate-search.component.html',
  styleUrl: './candidate-search.component.scss',
})
export class CandidateSearchComponent implements OnInit {
  private readonly candidatesService = inject(CandidatesService);

  protected readonly displayedColumns = ['name', 'title', 'experience', 'location', 'standing'];
  protected readonly candidates = signal<CandidateListItem[]>([]);
  protected readonly isLoading = signal(true);

  protected readonly filterForm = new FormGroup({
    search: new FormControl(''),
    locationText: new FormControl(''),
    minYearsExperience: new FormControl<number | null>(null),
  });

  ngOnInit(): void {
    this.load();
    this.filterForm.valueChanges.pipe(debounceTime(300)).subscribe(() => this.load());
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
