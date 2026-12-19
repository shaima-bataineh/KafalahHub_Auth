import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Dashboard } from './dashboard';

describe('Dashboard', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });
  it('shows four sample metrics with a link to the waiting list', () => {
    const view = TestBed.createComponent(Dashboard);
    view.detectChanges();
    expect(view.nativeElement.querySelectorAll('.metric')).toHaveLength(4);
    expect(view.nativeElement.querySelector('a.metric').getAttribute('href')).toEqual(
      '/admin/beneficiaries',
    );
  });
});
