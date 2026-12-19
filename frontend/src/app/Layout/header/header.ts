import { Component, signal, inject, DOCUMENT } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { Brand } from '../../Shared/Components/brand/brand';
import { DismissOutside } from '../../Shared/Directive/dismiss-outside';

@Component({
  selector: 'app-header',
  imports: [RouterLink, RouterLinkActive, Brand, DismissOutside],
  templateUrl: './header.html',
  styleUrl: './header.css',
  host: { '(window:scroll)': 'onScroll()' },
})
export class Header {
  protected readonly menuOpen = signal(false);
  protected readonly moreOpen = signal(false);
  protected readonly scrolled = signal(false);
  private readonly document = inject(DOCUMENT);

  protected onScroll() {
    this.scrolled.set((this.document.defaultView?.scrollY ?? 0) > 20);
  }

  protected close() {
    this.moreOpen.set(false);
    this.menuOpen.set(false);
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
