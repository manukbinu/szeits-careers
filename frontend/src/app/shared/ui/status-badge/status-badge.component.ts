import { Component, computed, input } from '@angular/core';
import { humanizeEnum } from '../../../core/models/enums';

type BadgeTone = 'positive' | 'negative' | 'warning' | 'neutral';

/** VacancyStatus/ApplicationStatus/InterviewStatus -> a color tone. Unmapped values fall back
 * to neutral so a new enum member never crashes this component. */
const TONE_BY_STATUS: Record<string, BadgeTone> = {
  Draft: 'neutral',
  Published: 'positive',
  Closed: 'neutral',
  Archived: 'neutral',
  Applied: 'neutral',
  UnderReview: 'warning',
  Shortlisted: 'positive',
  InterviewScheduled: 'warning',
  TechnicalRound: 'warning',
  HRRound: 'warning',
  Selected: 'positive',
  OfferReleased: 'positive',
  Joined: 'positive',
  Rejected: 'negative',
  Withdrawn: 'neutral',
  Active: 'positive',
  OnLeave: 'warning',
  Terminated: 'negative',
  Resigned: 'neutral',
};

@Component({
  selector: 'sz-status-badge',
  template: `<span class="status-badge" [class]="tone()">{{ label() }}</span>`,
})
export class StatusBadgeComponent {
  readonly status = input.required<string>();

  protected readonly tone = computed(() => TONE_BY_STATUS[this.status()] ?? 'neutral');
  protected readonly label = computed(() => humanizeEnum(this.status()));
}
