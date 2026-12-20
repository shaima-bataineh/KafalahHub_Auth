import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { DashboardLayout } from './dashboard-layout';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';

describe('AdminLayout', () => {
  beforeEach(() => {
        TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
  });

  it('updates access to the sidebar when toggled', () => {
    const view = TestBed.createComponent(DashboardLayout);
    view.detectChanges();
    const aside = view.nativeElement.querySelector('aside');
    const hidden = aside.hasAttribute('inert');
    view.nativeElement.querySelector('#sidebarToggle').click();
    view.detectChanges();
    expect(aside.hasAttribute('inert')).toBe(!hidden);
  });
});
