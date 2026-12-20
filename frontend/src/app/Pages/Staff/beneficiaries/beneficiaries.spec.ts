import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Beneficiaries } from './beneficiaries';

describe('Beneficiaries', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('searches names and cities and shows an empty result', () => {
    const view = TestBed.createComponent(Beneficiaries);
    view.detectChanges();
    const root: HTMLElement = view.nativeElement;
    const search = root.querySelector('input')!;
    search.value = 'irbid';
    search.dispatchEvent(new Event('input'));
    view.detectChanges();
    expect(root.querySelectorAll('tbody tr')).toHaveLength(2);
    search.value = 'xyz';
    search.dispatchEvent(new Event('input'));
    view.detectChanges();
    expect(root.textContent).toContain('No matching profiles');
  });
});
