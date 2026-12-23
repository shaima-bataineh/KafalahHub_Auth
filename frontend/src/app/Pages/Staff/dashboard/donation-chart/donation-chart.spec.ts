import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../../../environments/environment';
import { DonationChart } from './donation-chart';

describe('Donation charts', () => {
  let http: HttpTestingController;
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => http.verify());

  it('keeps all six UTC months in order across the new year and shows zero months in the table', async () => {
    const view = TestBed.createComponent(DonationChart);
    view.componentRef.setInput('kind', 'monthly');
    TestBed.tick();
    const req = http.expectOne(`${environment.apiUrl}/Dashboard/charts/monthly`);
    req.flush(
      ['2025-10', '2025-11', '2025-12', '2026-01', '2026-02', '2026-03'].map((month, i) => ({
        month,
        total: i * 10,
      })),
    );
    await view.whenStable();
    const root: HTMLElement = view.nativeElement;
    expect(root.querySelectorAll('tbody tr')).toHaveLength(6);
    expect(root.querySelector('tbody')!.textContent).toContain('Jan 2026');
    expect(root.querySelector('td')!.textContent).toContain('0 JOD');
    root.querySelector('button')!.click();
    view.detectChanges();
    expect(root.querySelector('canvas')).toBeNull();
    expect(root.querySelector('table')!.parentElement!.classList.contains('visually-hidden')).toBe(
      false,
    );
    root.querySelector('button')!.click();
    view.detectChanges();
    expect(root.querySelector('canvas')).toBeTruthy();
  });
  it('retries a category request independently and handles an all-zero period', async () => {
    const view = TestBed.createComponent(DonationChart);
    view.componentRef.setInput('kind', 'categories');
    TestBed.tick();
    const url = `${environment.apiUrl}/Dashboard/charts/by-category`;
    http.expectOne(url).flush({}, { status: 500, statusText: 'error' });
    await view.whenStable();
    const root: HTMLElement = view.nativeElement;
    root.querySelector<HTMLButtonElement>('[role=alert] button')!.click();
    TestBed.tick();
    http.expectOne(url).flush([{ needCategoryId: 1, categoryName: 'Education', total: 0 }]);
    await view.whenStable();
    expect(root.textContent).toContain('No category donations');
    expect(root.querySelector('canvas')).toBeNull();
  });
});
