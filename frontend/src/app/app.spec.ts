import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from './app.routes';

import { vi } from 'vitest';
import { environment } from '../environments/environment';
import { authInterceptor } from './Core/Interceptors/auth-interceptor';
import { TokenStorage } from './Core/Services/token-storage';
import { UserRole } from './Models/auth';

function signInAs(role: UserRole) {
  vi.spyOn(TestBed.inject(TokenStorage), 'read').mockReturnValue({
    token: 'test-token',
    expiresAt: '2099-01-01T00:00:00Z',
    role,
    refreshToken: 'test-refresh',
    email: 'user@kafalahub.org',
  });
}

describe('KafalaHub routes', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter(routes, withComponentInputBinding()),
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting(),
      ],
    });
  });

  afterEach(() => vi.restoreAllMocks());

  it('switches layouts and resolves profiles through the router', async () => {
    signInAs('Admin');
    const harness = await RouterTestingHarness.create('/');
    expect(harness.routeNativeElement?.querySelector('app-header')).toBeTruthy();
    await harness.navigateByUrl('/admin/dashboard');
    expect(harness.routeNativeElement?.querySelector('app-dashboard-header')).toBeTruthy();
    expect(harness.routeNativeElement?.querySelector('app-header')).toBeNull();
    await harness.navigateByUrl('/children/2');
    expect(harness.routeNativeElement?.querySelector('h1')?.textContent).toContain('Omar');
    expect(harness.routeNativeElement?.querySelector('app-dashboard-header')).toBeNull();
  });

  it('sends a visitor from a private area to the login page', async () => {
    const harness = await RouterTestingHarness.create('/admin/dashboard');
    expect(TestBed.inject(Router).url).toContain('/login?returnUrl=%2Fadmin%2Fdashboard');
    expect(harness.routeNativeElement?.querySelector('app-login')).toBeTruthy();
  });

  it('keeps a sponsor out of the admin area', async () => {
    signInAs('Sponsor');
    await RouterTestingHarness.create('/admin/dashboard');
    expect(TestBed.inject(Router).url).toBe('/sponsor/dashboard');
    const http = TestBed.inject(HttpTestingController);
    const request = http.expectOne(`${environment.apiUrl}/Dashboard/my`);
    expect(request.request.headers.get('Authorization')).toBe('Bearer test-token');
    request.flush({ totalGiven: 10, activeSponsorships: 1, paymentsThisYear: 1 });
    http.expectNone(`${environment.apiUrl}/Dashboard`);
  });

  it('keeps a case officer on the shared staff dashboard and out of user management', async () => {
    signInAs('CaseOfficer');
    const harness = await RouterTestingHarness.create('/admin/users');
    expect(TestBed.inject(Router).url).toBe('/staff/dashboard');
    const http = TestBed.inject(HttpTestingController);
    const request = http.expectOne(`${environment.apiUrl}/Dashboard`);
    expect(request.request.headers.get('Authorization')).toBe('Bearer test-token');
    request.flush({
      activeSponsorships: 0,
      donationsThisMonth: 0,
      childrenWaiting: 0,
      collectionRate: 0,
    });
    harness.detectChanges();
    expect(
      harness.routeNativeElement?.querySelector('a[href="/staff/donations-reports"]'),
    ).toBeTruthy();
    expect(harness.routeNativeElement?.querySelector('a[href$="/users"]')).toBeNull();
  });

  it('redirects a sponsor opening a staff report without requesting any report data', async () => {
    signInAs('Sponsor');
    await RouterTestingHarness.create('/staff/donations-reports');
    expect(TestBed.inject(Router).url).toBe('/sponsor/dashboard');
    TestBed.inject(HttpTestingController).expectNone((req) => req.url.includes('/Reports/'));
  });

  it('handles an unknown route', async () => {
    const harness = await RouterTestingHarness.create('/not-a-page');
    expect(harness.routeNativeElement?.querySelector('app-not-found')).toBeTruthy();
  });
});
