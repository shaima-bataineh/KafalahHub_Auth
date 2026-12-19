import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminHeader } from './admin-header';

describe('AdminHeader', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('announces and toggles the sidebar', () => {
    const view = TestBed.createComponent(AdminHeader);
    view.componentRef.setInput('expanded', false);
    view.detectChanges();
    const handler = vi.fn();
    view.componentInstance.toggle.subscribe(handler);
    const toggle = view.nativeElement.querySelector('button');
    expect(toggle.getAttribute('aria-expanded')).toBe('false');
    toggle.click();
    expect(handler).toHaveBeenCalled();
  });
});
