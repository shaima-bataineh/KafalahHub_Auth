import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { InitialLoad } from '../../../Core/Services/initial-load';
import { Preloader } from './preloader';

it('removes the loader when the initial document is ready', () => {
  const loading = signal(true);
  TestBed.configureTestingModule({ providers: [{ provide: InitialLoad, useValue: { loading } }] });
  const view = TestBed.createComponent(Preloader);
  view.detectChanges();
  expect(view.nativeElement.querySelector('[role="status"]').textContent).toContain('KafalaHub');
  loading.set(false);
  view.detectChanges();
  expect(view.nativeElement.querySelector('[role="status"]')).toBeNull();
});
