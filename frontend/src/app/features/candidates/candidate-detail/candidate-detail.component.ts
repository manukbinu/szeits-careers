import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { ActivatedRoute } from '@angular/router';
import { CandidatesService } from '../candidates.service';
import { ProfileFormComponent } from '../profile-form/profile-form.component';

@Component({
  selector: 'sz-candidate-detail',
  imports: [ProfileFormComponent, MatButtonModule, MatIconModule],
  templateUrl: './candidate-detail.component.html',
})
export class CandidateDetailComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly candidatesService = inject(CandidatesService);

  protected readonly candidateId = Number(this.route.snapshot.paramMap.get('id'));
  protected readonly savedMessage = signal<string | null>(null);

  protected get resumeDownloadUrl(): string {
    return this.candidatesService.resumeDownloadUrl(this.candidateId);
  }

  onSaved(): void {
    this.savedMessage.set('Profile saved.');
    setTimeout(() => this.savedMessage.set(null), 3000);
  }
}
