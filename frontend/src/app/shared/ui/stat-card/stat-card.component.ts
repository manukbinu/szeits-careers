import { Component, input } from '@angular/core';
import { Params, RouterLink } from '@angular/router';

@Component({
  selector: 'sz-stat-card',
  imports: [RouterLink],
  template: `
    @if (link()) {
      <a class="glass stat-card clickable" [routerLink]="link()" [queryParams]="queryParams()">
        <div class="stat-value text-gradient">{{ value() ?? '—' }}</div>
        <div class="stat-label">{{ label() }}</div>
      </a>
    } @else {
      <div class="glass stat-card">
        <div class="stat-value text-gradient">{{ value() ?? '—' }}</div>
        <div class="stat-label">{{ label() }}</div>
      </div>
    }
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

      &.clickable {
        display: block;
        text-decoration: none;
        color: inherit;
        cursor: pointer;
        transition: transform 0.15s ease;

        &:hover {
          transform: translateY(-2px);
        }
      }
    }
  `,
})
export class StatCardComponent {
  readonly value = input<string | number | null | undefined>(null);
  readonly label = input.required<string>();
  readonly link = input<string | null>(null);
  readonly queryParams = input<Params | undefined>(undefined);
}
