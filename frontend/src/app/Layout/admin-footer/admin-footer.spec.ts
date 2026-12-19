import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminFooter } from './admin-footer';

describe('AdminFooter', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('labels the workspace as a preview', () => {
    const view = TestBed.createComponent(AdminFooter);
    view.detectChanges();
    expect(view.nativeElement.textContent).toContain('preview');
  });
});
