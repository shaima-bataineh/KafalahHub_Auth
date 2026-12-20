import { Component, computed, input } from '@angular/core';
import { initialsOf } from '../../../Core/Utils/initials';

/** Round avatar with the user's initials, the name, and an optional line under it. */
@Component({
  selector: 'app-user-badge',
  template: `
    <span class="badge-root" [attr.title]="tooltip() || null">
      <span class="avatar" aria-hidden="true">{{ initials() }}</span>
      <span class="text" [class.hide-on-mobile]="collapseOnMobile()">
        <span class="name">{{ name() }}</span>
        @if (subtitle()) {
          <span class="subtitle">{{ subtitle() }}</span>
        }
      </span>
    </span>
  `,
  styleUrl: './user-badge.css',
})
export class UserBadge {
  readonly name = input.required<string>();
  readonly subtitle = input('');
  readonly tooltip = input('');
  readonly collapseOnMobile = input(false);
  protected readonly initials = computed(() => initialsOf(this.name()));
}