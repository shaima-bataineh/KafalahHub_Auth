import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter, withComponentInputBinding } from '@angular/router';
import { RouterTestingHarness } from '@angular/router/testing';
import { routes } from './app.routes';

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

  it('switches layouts and resolves profiles through the router', async () => {
    const harness = await RouterTestingHarness.create('/');
    expect(harness.routeNativeElement?.querySelector('app-header')).toBeTruthy();
    await harness.navigateByUrl('/admin/dashboard');
    expect(harness.routeNativeElement?.querySelector('app-dashboard-header')).toBeTruthy();
    expect(harness.routeNativeElement?.querySelector('app-header')).toBeNull();
    await harness.navigateByUrl('/children/2');
    expect(harness.routeNativeElement?.querySelector('h1')?.textContent).toContain('Omar');
    expect(harness.routeNativeElement?.querySelector('app-dashboard-header')).toBeNull();
  });

  it('handles an unknown route', async () => {
    const harness = await RouterTestingHarness.create('/not-a-page');
    expect(harness.routeNativeElement?.querySelector('app-not-found')).toBeTruthy();
  });
});