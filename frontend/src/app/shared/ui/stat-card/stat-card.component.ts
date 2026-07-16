import { Component, input } from '@angular/core';

@Component({
  selector: 'sz-stat-card',
  template: `
    <div class="glass stat-card">
      <div class="stat-value text-gradient">{{ value() ?? '—' }}</div>
      <div class="stat-label">{{ label() }}</div>
    </div>
  `,
  styles: `
    .stat-card {
      padding: 1.25rem 1.5rem;
      border-radius: 1.25rem;

      .stat-value {
        font-size: 1.75rem;
        font-weight: 700;
      }

      .stat-label {
        color: var(--muted);
        font-size: 0.85rem;
      }
    }
  `,
})
export class StatCardComponent {
  readonly value = input<string | number | null | undefined>(null);
  readonly label = input.required<string>();
}
