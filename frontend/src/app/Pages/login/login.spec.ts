import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Login } from './login';

describe('Login', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
  });

  it('lets the visitor submit the form', () => {
    const view = TestBed.createComponent(Login);
    view.detectChanges();
    expect(view.nativeElement.querySelector('[type=submit]').disabled).toBe(false);
  });

  it('links to the register page', () => {
    const view = TestBed.createComponent(Login);
    view.detectChanges();
    expect(view.nativeElement.querySelector('a[href="/register"]')).toBeTruthy();
  });
});