import { afterNextRender, DestroyRef, DOCUMENT, inject, Injectable, signal } from '@angular/core';

const HOLD_AFTER_LOAD_MS = 400;
const MAX_WAIT_MS = 2500;

// One loading cycle for the document. Router navigation never restarts it.
@Injectable({ providedIn: 'root' })
export class InitialLoad {
  private readonly pending = signal(true);
  readonly loading = this.pending.asReadonly();

  constructor() {
    const document = inject(DOCUMENT);
    const destroyRef = inject(DestroyRef);

    afterNextRender(() => {
      const win = document.defaultView;
      if (!win || win.matchMedia?.('(prefers-reduced-motion: reduce)').matches) {
        this.pending.set(false);
        return;
      }

      // A slow image must not hold the page indefinitely.
      const deadline = win.performance.now() + MAX_WAIT_MS;
      let timer: number;
      const finish = () => {
        win.removeEventListener('load', onLoad);
        this.pending.set(false);
      };
      const onLoad = () => {
        win.clearTimeout(timer);
        const remaining = deadline - win.performance.now();
        timer = win.setTimeout(finish, Math.min(HOLD_AFTER_LOAD_MS, remaining));
      };

      if (document.readyState === 'complete') {
        onLoad();
      } else {
        timer = win.setTimeout(finish, MAX_WAIT_MS);
        win.addEventListener('load', onLoad, { once: true });
      }
      destroyRef.onDestroy(() => {
        win.clearTimeout(timer);
        win.removeEventListener('load', onLoad);
      });
    });
  }
}
