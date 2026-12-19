import {
  afterNextRender,
  DestroyRef,
  Directive,
  ElementRef,
  inject,
  input,
  numberAttribute,
  signal,
} from '@angular/core';
import { InitialLoad } from '../../Core/Services/initial-load';

type RevealEffect = '' | 'fade-up' | 'fade-right' | 'fade-left' | 'zoom-in';

@Directive({
  selector: '[appReveal]',
  host: {
    '[attr.data-reveal]': 'appReveal() || "fade-up"',
    '[style.--reveal-delay]': 'revealDelay() + "ms"',
    '[class.reveal-pending]': 'phase() === "waiting" || (phase() === "entering" && loading())',
    '[class.reveal-enter]': 'phase() === "entering" && !loading()',
    '(animationend)': 'onAnimationEnd($event)',
    '(focusin)': 'showImmediately()',
  },
})
export class Reveal {
  readonly appReveal = input<RevealEffect>('');
  readonly revealDelay = input(0, { transform: numberAttribute });
  protected readonly loading = inject(InitialLoad).loading;
  private observer?: IntersectionObserver;
  protected readonly phase = signal<'static' | 'waiting' | 'entering'>('static');

  constructor() {
    const element = inject(ElementRef<HTMLElement>).nativeElement;
    const destroyRef = inject(DestroyRef);

    // Keep SSR, reduced-motion and unsupported browsers readable without animations.
    afterNextRender(() => {
      if (
        typeof IntersectionObserver === 'undefined' ||
        window.matchMedia?.('(prefers-reduced-motion: reduce)').matches
      )
        return;

      this.observer = new IntersectionObserver(
        (entries) => {
          if (entries.some((entry) => entry.isIntersecting)) {
            this.phase.set('entering');
            this.observer?.disconnect();
          }
        },
        { rootMargin: '0px 0px -80px 0px' },
      );

      this.phase.set('waiting');
      this.observer.observe(element);
      destroyRef.onDestroy(() => this.observer?.disconnect());
    });
  }

  protected onAnimationEnd(event: AnimationEvent) {
    if (event.animationName === 'reveal-in') this.showImmediately();
  }

  protected showImmediately() {
    this.observer?.disconnect();
    this.phase.set('static');
  }
}
