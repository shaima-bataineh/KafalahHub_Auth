import { Component, DOCUMENT, DestroyRef, computed, inject, signal } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { menuFor } from '../../Core/Navigation/sidebar-menu';
import { Auth } from '../../Core/Services/auth';
import { DashboardFooter } from '../dashboard-footer/dashboard-footer';
import { DashboardHeader } from '../dashboard-header/dashboard-header';

@Component({
  selector: 'app-dashboard-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, DashboardHeader, DashboardFooter],
  templateUrl: './dashboard-layout.html',
  styleUrl: './dashboard-layout.css',
  host: { '(document:keydown.escape)': 'closeMobile()' },
})
export class DashboardLayout {
  private readonly auth = inject(Auth);
  private readonly router = inject(Router);
  private readonly desktop = inject(DOCUMENT).defaultView?.matchMedia?.('(min-width: 992px)');
  protected readonly menu = computed(() => menuFor(this.auth.session()?.role));
  protected readonly expanded = signal(this.desktop?.matches ?? false);

  constructor() {
    const reset = () => this.expanded.set(!!this.desktop?.matches);
    this.desktop?.addEventListener('change', reset);
    inject(DestroyRef).onDestroy(() => this.desktop?.removeEventListener('change', reset));
  }

  protected closeMobile() {
    if (!this.desktop?.matches) this.expanded.set(false);
  }

  protected toggle() {
    this.expanded.update((open) => !open);
  }

  protected logout() {
    this.auth.logout();
    this.router.navigateByUrl('/login');
  }
}