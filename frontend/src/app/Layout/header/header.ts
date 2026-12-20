import { Component, computed, inject, signal, DOCUMENT } from '@angular/core';
import { IsActiveMatchOptions, Router, RouterLink, RouterLinkActive } from '@angular/router';
import { Auth } from '../../Core/Services/auth';
import { Profile } from '../../Core/Services/profile';
import { homeRouteFor } from '../../Core/Utils/home-route';
import { Brand } from '../../Shared/Components/brand/brand';
import { UserBadge } from '../../Shared/Components/user-badge/user-badge';
import { DismissOutside } from '../../Shared/Directive/dismiss-outside';
import { roleLabelOf } from '../../Core/Utils/role-label';
@Component({
  selector: 'app-header',
  imports: [RouterLink, RouterLinkActive, Brand, DismissOutside, UserBadge],
  templateUrl: './header.html',
  styleUrl: './header.css',
  host: { '(window:scroll)': 'onScroll()' },
})
export class Header {
  protected readonly auth = inject(Auth);
  private readonly profile = inject(Profile);
  private readonly router = inject(Router);
  private readonly document = inject(DOCUMENT);

  protected readonly menuOpen = signal(false);
  protected readonly moreOpen = signal(false);
  protected readonly scrolled = signal(false);
  protected readonly homeRouteFor = homeRouteFor;
  protected readonly roleLabelOf = roleLabelOf;
    /** A home-page link is active only when the URL fragment matches exactly. */
  protected readonly sectionMatch: IsActiveMatchOptions = {
    paths: 'exact',
    queryParams: 'ignored',
    matrixParams: 'ignored',
    fragment: 'exact',
  };
  /** The full name once the profile is loaded, and the email until then. */
  protected readonly displayName = computed(
    () => this.profile.current()?.fullName ?? this.auth.session()?.email ?? '',
  );

  protected onScroll() {
    this.scrolled.set((this.document.defaultView?.scrollY ?? 0) > 20);
  }

  protected close() {
    this.moreOpen.set(false);
    this.menuOpen.set(false);
  }

  protected logout() {
    this.close();
    this.auth.logout();
    this.router.navigateByUrl('/');
  }

  protected onEscape(toggle: HTMLButtonElement, more: HTMLButtonElement) {
    if (this.moreOpen()) {
      this.moreOpen.set(false);
      more.focus();
    } else if (this.menuOpen()) {
      this.close();
      toggle.focus();
    }
  }
}