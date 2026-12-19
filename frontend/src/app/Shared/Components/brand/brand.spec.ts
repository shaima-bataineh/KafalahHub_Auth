import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Brand } from './brand';

describe('Brand', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });
  it('links back to the public home page', () => {
    const view = TestBed.createComponent(Brand);
    view.detectChanges();
    expect(view.nativeElement.querySelector('a').getAttribute('href')).toBe('/');
  });
});
