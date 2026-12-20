import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Register } from './register';

describe('Register', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideRouter([]), provideHttpClient(), provideHttpClientTesting()],
    });
  });

  it('starts on the account step', () => {
    const view = TestBed.createComponent(Register);
    view.detectChanges();
    expect(view.nativeElement.querySelector('#fullName')).toBeTruthy();
  });

  it('stays on the step and shows a message while the fields are invalid', () => {
    const view = TestBed.createComponent(Register);
    view.detectChanges();
    view.nativeElement.querySelector('button[type=submit]').click();
    view.detectChanges();
    expect(view.nativeElement.querySelector('#fullName')).toBeTruthy();
    expect(view.nativeElement.querySelector('[role=alert]')).toBeTruthy();
  });
});