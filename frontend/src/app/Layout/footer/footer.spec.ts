import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Footer } from './footer';

describe('Footer', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });
  it('retains the original attribution links', () => {
    const view = TestBed.createComponent(Footer);
    view.detectChanges();
    const links: NodeListOf<HTMLAnchorElement> =
      view.nativeElement.querySelectorAll('a[href^="https"]');
    expect(Array.from(links, (a) => a.textContent)).toEqual(['K29Solutions', 'ThemeWagon']);
  });
});
