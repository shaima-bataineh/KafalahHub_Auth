import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Profile } from '../../../Core/Services/profile';
import { NotificationBell } from '../notification-bell/notification-bell';
import { UserBadge } from '../user-badge/user-badge';

/** Right-hand header block shared by every role: website link, notifications, user pill. */
@Component({
  selector: 'app-header-actions',
  imports: [RouterLink, NotificationBell, UserBadge],
  template: `
    <div class="actions">
      <a class="icon-btn" routerLink="/" title="View website" aria-label="View website">
        <i class="bi bi-house-door" aria-hidden="true"></i>
      </a>
      <app-notification-bell />
      @if (profile.current(); as user) {
        <app-user-badge
          [name]="user.fullName"
          [subtitle]="user.email"
          [collapseOnMobile]="true"
        />
      }
    </div>
  `,
  styleUrl: './header-actions.css',
})
export class HeaderActions {
  protected readonly profile = inject(Profile);
}