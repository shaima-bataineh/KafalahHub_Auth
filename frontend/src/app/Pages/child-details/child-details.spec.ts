import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ChildDetails } from './child-details';

describe('ChildDetails', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('updates on id changes and handles unknown ids', () => {
    const view = TestBed.createComponent(ChildDetails);
    view.componentRef.setInput('id', '1');
    view.detectChanges();
    expect(view.nativeElement.textContent).toContain('40 JOD');
    view.componentRef.setInput('id', '404');
    view.detectChanges();
    expect(view.nativeElement.querySelector('app-not-found')).toBeTruthy();
  });
});
