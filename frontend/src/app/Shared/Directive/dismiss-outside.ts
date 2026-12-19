import { Directive, ElementRef, inject, output } from '@angular/core';

// Close an open navigation panel when a click or keyboard focus leaves it.
@Directive({
  selector: '[appDismissOutside]',
  host: { '(document:click)': 'check($event)', '(document:focusin)': 'check($event)' },
})
export class DismissOutside {
  private readonly host = inject(ElementRef<HTMLElement>);
  readonly appDismissOutside = output<void>();

  protected check(event: Event) {
    if (!event.composedPath().includes(this.host.nativeElement)) {
      this.appDismissOutside.emit();
    }
  }
}
