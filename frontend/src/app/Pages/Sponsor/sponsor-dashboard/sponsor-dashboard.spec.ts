import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../../environments/environment';
import { SponsorDashboard } from './sponsor-dashboard';

it('uses only the authenticated sponsor summary and displays the payment count', async () => {
  TestBed.configureTestingModule({
    providers: [provideHttpClient(), provideHttpClientTesting()],
  });

  const http = TestBed.inject(HttpTestingController);
  const view = TestBed.createComponent(SponsorDashboard);
  TestBed.tick();
  const request = http.expectOne(`${environment.apiUrl}/Dashboard/my`);
  expect(request.request.method).toBe('GET');
  request.flush({ totalGiven: 73.25, activeSponsorships: 1, paymentsThisYear: 0 });
  await view.whenStable();
  const root: HTMLElement = view.nativeElement;
  expect([...root.querySelectorAll('.metric strong')].map((el) => el.textContent?.trim())).toEqual([
    '73.25 JOD',
    '1',
    '0',
  ]);
  expect(root.querySelector('a[href="/admin/dashboard"]')).toBeNull();
  http.verify();
});
