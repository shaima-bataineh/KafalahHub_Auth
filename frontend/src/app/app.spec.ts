import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from './app.routes';

const SESSION_KEY = 'kafalahub.session';

function signInAs(role: string) {
  localStorage.setItem(
    SESSION_KEY,
    JSON.stringify({
      token: 'test-token',
      expiresAt: '2099-01-01T00:00:00Z',
      role,
      refreshToken: 'test-refresh',
      email: 'user@kafalahub.org',
    }),
  );
}

describe('KafalaHub routes', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideRouter(routes, withComponentInputBinding()),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });
  });

  afterEach(() => localStorage.removeItem(SESSION_KEY));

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
  });

  it('handles an unknown route', async () => {
    const harness = await RouterTestingHarness.create('/not-a-page');
    expect(harness.routeNativeElement?.querySelector('app-not-found')).toBeTruthy();
  });
});