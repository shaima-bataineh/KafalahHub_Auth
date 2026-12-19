import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { PublicLayout } from './public-layout';

describe('PublicLayout', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });
  it('wraps routed content with the public navigation and credits', () => {
    const view = TestBed.createComponent(PublicLayout);
    view.detectChanges();
    const root: HTMLElement = view.nativeElement;
    expect(root.querySelector('app-header')).toBeTruthy();
    expect(root.querySelector('main router-outlet')).toBeTruthy();
    expect(root.querySelector('app-footer')).toBeTruthy();
  });
});
