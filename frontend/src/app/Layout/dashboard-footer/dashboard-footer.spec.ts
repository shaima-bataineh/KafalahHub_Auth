import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { DashboardFooter } from './dashboard-footer';

describe('DashboardFooter', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('shows the site name', () => {
    const view = TestBed.createComponent(DashboardFooter);
    view.detectChanges();
    expect(view.nativeElement.textContent).toContain('KafalaHub');
  });
});