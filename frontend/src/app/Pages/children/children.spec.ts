import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Children } from './children';

describe('Children', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });
  it('returns to the first page after filtering by city', () => {
    const view = TestBed.createComponent(Children);
    view.detectChanges();
    const root: HTMLElement = view.nativeElement;
    root.querySelector<HTMLButtonElement>('[aria-label="Next page"]')!.click();
    view.detectChanges();
    expect(root.textContent).toContain('Page 2');
    const select = root.querySelector('select')!;
    select.value = 'Amman';
    select.dispatchEvent(new Event('change'));
    view.detectChanges();
    expect(root.querySelectorAll('app-child-card').length).toBe(2);
    expect(root.textContent).toContain('Mira');
  });
});
