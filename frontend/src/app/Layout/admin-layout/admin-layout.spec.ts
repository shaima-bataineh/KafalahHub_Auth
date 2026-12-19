import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminLayout } from './admin-layout';

describe('AdminLayout', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('updates access to the sidebar when toggled', () => {
    const view = TestBed.createComponent(AdminLayout);
    view.detectChanges();
    const aside = view.nativeElement.querySelector('aside');
    const hidden = aside.hasAttribute('inert');
    view.nativeElement.querySelector('#sidebarToggle').click();
    view.detectChanges();
    expect(aside.hasAttribute('inert')).toBe(!hidden);
  });
});
