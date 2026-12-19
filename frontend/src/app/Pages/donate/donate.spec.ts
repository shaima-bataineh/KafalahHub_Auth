import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Donate } from './donate';

describe('Donate', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('selects a linked category and never enables checkout', () => {
    const view = TestBed.createComponent(Donate);
    view.componentRef.setInput('category', '2');
    view.detectChanges();
    expect(view.nativeElement.querySelector('h2').textContent).toBe('Health');
    expect(view.nativeElement.querySelector('.btn-hw-primary').disabled).toBe(true);
  });
});
