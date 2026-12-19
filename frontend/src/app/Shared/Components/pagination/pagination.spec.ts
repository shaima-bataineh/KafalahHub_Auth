import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Pagination } from './pagination';

describe('Pagination', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('emits a valid next page and disables previous on page one', () => {
    const view = TestBed.createComponent(Pagination);
    view.componentRef.setInput('page', 1);
    view.componentRef.setInput('totalPages', 2);
    const changed = vi.fn();
    view.componentInstance.pageChange.subscribe(changed);
    view.detectChanges();
    const buttons = view.nativeElement.querySelectorAll('button');
    expect(buttons[0].disabled).toBe(true);
    buttons[1].click();
    expect(changed).toHaveBeenCalledWith(2);
  });
});
