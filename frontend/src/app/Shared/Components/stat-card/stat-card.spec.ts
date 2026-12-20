import { TestBed } from '@angular/core/testing';
import { StatCard } from './stat-card';

it('keeps a zero visible and displays a rate without multiplying by 100', () => {
  const view = TestBed.createComponent(StatCard);
  view.componentRef.setInput('label', 'Collection rate');
  view.componentRef.setInput('icon', 'graph-up-arrow');
  view.componentRef.setInput('unit', '%');
  view.componentRef.setInput('value', 0);
  view.detectChanges();
  const value = view.nativeElement.querySelector('strong');
  expect(value.textContent.trim()).toBe('0%');
  view.componentRef.setInput('value', 87.5);
  view.detectChanges();
  expect(value.textContent.trim()).toBe('87.5%');
});
