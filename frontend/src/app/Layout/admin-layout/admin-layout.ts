import { Component, DOCUMENT, DestroyRef, inject, signal } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { AdminHeader } from '../admin-header/admin-header';
import { AdminFooter } from '../admin-footer/admin-footer';

@Component({
  selector: 'app-admin-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, AdminHeader, AdminFooter],
  templateUrl: './admin-layout.html',
  styleUrl: './admin-layout.css',
  host: { '(document:keydown.escape)': 'closeMobile()' },
})
export class AdminLayout {
  private readonly desktop = inject(DOCUMENT).defaultView?.matchMedia?.('(min-width: 992px)');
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
}
