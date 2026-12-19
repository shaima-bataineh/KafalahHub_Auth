import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Header } from './header';

describe('Header', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('closes the dropdown when focus leaves the header', () => {
    const view = TestBed.createComponent(Header);
    view.detectChanges();
    const root: HTMLElement = view.nativeElement;
    const trigger = root.querySelector<HTMLButtonElement>('[aria-controls="moreMenu"]')!;
    trigger.click();
    view.detectChanges();
    expect(trigger.getAttribute('aria-expanded')).toBe('true');
    document.body.dispatchEvent(new FocusEvent('focusin', { bubbles: true }));
    view.detectChanges();
    expect(trigger.getAttribute('aria-expanded')).toBe('false');
  });

  it('toggles both menus and closes them on navigation', () => {
    const view = TestBed.createComponent(Header);
    view.detectChanges();
    const root: HTMLElement = view.nativeElement;
    for (const control of ['navMenu', 'moreMenu']) {
      root.querySelector<HTMLButtonElement>('[aria-controls="' + control + '"]')!.click();
      view.detectChanges();
      expect(root.querySelector('#' + control)?.classList.contains('show')).toBe(true);
    }
    root.querySelector<HTMLAnchorElement>('#moreMenu a')!.click();
    view.detectChanges();
    expect(root.querySelector('.show')).toBeNull();
  });
});
