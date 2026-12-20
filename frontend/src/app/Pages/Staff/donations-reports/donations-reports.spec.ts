import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { environment } from '../../../../environments/environment';
import { DonationsReports } from './donations-reports';

describe('Donation report', () => {
  let http: HttpTestingController;
  let view: ComponentFixture<DonationsReports>;
  let root: HTMLElement;
  const url = `${environment.apiUrl}/Reports/donations`;

  function setDate(id: string, value: string) {
    const el = root.querySelector<HTMLInputElement>('#' + id)!;
    el.value = value;
    el.dispatchEvent(new Event('input'));
    view.detectChanges();
  }
  function submit() {
    root.querySelector('form')!.dispatchEvent(new Event('submit', { cancelable: true }));
    view.detectChanges();
  }
  function setup() {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
    http = TestBed.inject(HttpTestingController);
    view = TestBed.createComponent(DonationsReports);
    root = view.nativeElement;
    view.detectChanges();
  }
  afterEach(() => {
    http.verify();
    vi.restoreAllMocks();
    vi.useRealTimers();
  });

  it('rejects reversed or incomplete date ranges before requesting the report', () => {
    setup();
    setDate('from', '2026-12-10');
    setDate('to', '2026-12-09');
    submit();
    expect(root.textContent).toContain('on or after');
    setDate('from', '');
    submit();
    expect(root.textContent).toContain('Select both dates');
    http.expectNone((req) => req.url === url);
  });

  it('passes an inclusive one-day range, downloads once, then releases the object URL', () => {
    setup();
    const anchorClick = vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(() => {});
    const create = vi.spyOn(URL, 'createObjectURL').mockReturnValue('blob:test');
    const revoke = vi.spyOn(URL, 'revokeObjectURL').mockImplementation(() => {});
    vi.useFakeTimers();
    setDate('from', '2026-01-01');
    setDate('to', '2026-01-01');
    submit();
    submit();
    const request = http.expectOne((req) => req.url === url);
    expect(request.request.method).toBe('GET');
    expect(request.request.params.get('from')).toBe('2026-01-01');
    expect(request.request.params.get('to')).toBe('2026-01-01');
    expect(request.request.responseType).toBe('blob');
    expect(root.textContent).toContain('Preparing PDF');
    const pdf = new Blob(['%PDF-1.7'], { type: 'application/pdf' });
    request.flush(pdf);
    view.detectChanges();
    expect(create).toHaveBeenCalledWith(pdf);
    expect(anchorClick).toHaveBeenCalledOnce();
    expect(root.textContent).toContain('donations-report-20260101-20260101.pdf');
    vi.advanceTimersByTime(1100);
    expect(revoke).toHaveBeenCalledWith('blob:test');
  });

  it('keeps forbidden and non-PDF responses out of the downloads folder and permits retry', () => {
    setup();
    const click = vi.spyOn(HTMLAnchorElement.prototype, 'click').mockImplementation(() => {});
    submit();
    http
      .expectOne((req) => req.url === url)
      .flush(new Blob(), { status: 403, statusText: 'Forbidden' });
    view.detectChanges();
    expect(root.textContent).toContain('does not have access');
    submit();
    http.expectOne((req) => req.url === url).flush(new Blob(['<html>'], { type: 'text/html' }));
    view.detectChanges();
    expect(root.textContent).toContain('Could not download');
    expect(click).not.toHaveBeenCalled();
  });
});
