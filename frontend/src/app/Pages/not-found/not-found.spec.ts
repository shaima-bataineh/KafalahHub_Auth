import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { NotFound } from './not-found';

describe('NotFound', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });
  it('offers a route home', () => {
    const view = TestBed.createComponent(NotFound);
    view.detectChanges();
    expect(view.nativeElement.querySelector('a').getAttribute('href')).toBe('/');
  });
});
