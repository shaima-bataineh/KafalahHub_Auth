import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { environment } from '../../../../environments/environment';
import { Dashboard } from './dashboard';

describe('Staff dashboard', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
  });
  afterEach(() => {
    TestBed.inject(HttpTestingController).verify();
  });

  it('shows no metrics on failure and retries the staff request', async () => {
    const view = TestBed.createComponent(Dashboard);
    const http = TestBed.inject(HttpTestingController);
    TestBed.tick();
    http.expectOne(`${environment.apiUrl}/Dashboard/charts/monthly`).flush([]);
    http.expectOne(`${environment.apiUrl}/Dashboard/charts/by-category`).flush([]);
    const request = http.expectOne(`${environment.apiUrl}/Dashboard`);
    expect(request.request.method).toBe('GET');
    request.flush(
      { title: 'This account does not have access.' },
      { status: 403, statusText: 'Forbidden' },
    );
    await view.whenStable();
    const root = view.nativeElement as HTMLElement;
    expect(root.querySelector('[role=alert]')?.textContent).toContain('does not have access');
    expect(root.querySelectorAll('.metric')).toHaveLength(0);
    root.querySelector<HTMLButtonElement>('[role=alert] button')!.click();
    TestBed.tick();
    http.expectOne(`${environment.apiUrl}/Dashboard`).flush({
      activeSponsorships: 12,
      childrenWaiting: 0,
      donationsThisMonth: 1234.56,
      collectionRate: 67.5,
    });
    await view.whenStable();
    expect(
      [...root.querySelectorAll('.metric strong')].map((el) => el.textContent?.trim()),
    ).toEqual(['12', '0', '1,234.56 JOD', '67.5%']);
  });
});
