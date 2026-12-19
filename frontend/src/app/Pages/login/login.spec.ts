import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Login } from './login';

describe('Login', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('cannot send credentials from the preview', () => {
    const view = TestBed.createComponent(Login);
    view.detectChanges();
    expect(view.nativeElement.querySelector('[type=submit]').disabled).toBe(true);
  });
});
