import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { DashboardHeader } from './dashboard-header';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
describe('AdminHeader', () => {
  beforeEach(() => {
        TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
  });

  it('announces and toggles the sidebar', () => {
    const view = TestBed.createComponent(DashboardHeader);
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
