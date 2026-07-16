import { Component, signal } from '@angular/core';
import { ProfileFormComponent } from '../profile-form/profile-form.component';

@Component({
  selector: 'sz-my-profile',
  imports: [ProfileFormComponent],
  templateUrl: './my-profile.component.html',
})
export class MyProfileComponent {
  protected readonly savedMessage = signal<string | null>(null);

  onSaved(): void {
    this.savedMessage.set('Profile saved.');
    setTimeout(() => this.savedMessage.set(null), 3000);
  }
}
