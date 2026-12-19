import { Component, signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { InitialLoad } from '../../Core/Services/initial-load';
import { Reveal } from './reveal';

@Component({
  imports: [Reveal],
  template: '<section appReveal="fade-left" revealDelay="120"><button>Explore</button></section>',
})
class Example {}

describe('Reveal', () => {
  const loading = signal(true);
  let enter: () => void;
  const disconnect = vi.fn();

  beforeEach(() => {
    loading.set(true);
    disconnect.mockReset();
    vi.stubGlobal(
      'IntersectionObserver',
      class {
        constructor(callback: IntersectionObserverCallback) {
          enter = () =>
            callback(
              [{ isIntersecting: true } as IntersectionObserverEntry],
              this as unknown as IntersectionObserver,
            );
        }
        observe() {}
        disconnect = disconnect;
      },
    );
    TestBed.configureTestingModule({
      providers: [{ provide: InitialLoad, useValue: { loading } }],
    });
  });

  afterEach(() => vi.unstubAllGlobals());

  it('starts the first reveal only after loading and stops observing', () => {
    const view = TestBed.createComponent(Example);
    view.detectChanges();
    const section: HTMLElement = view.nativeElement.querySelector('section');
    expect(section.classList.contains('reveal-pending')).toBe(true);
    enter();
    view.detectChanges();
    expect(disconnect).toHaveBeenCalled();
    expect(section.classList.contains('reveal-enter')).toBe(false);
    loading.set(false);
    view.detectChanges();
    expect(section.classList.contains('reveal-enter')).toBe(true);
    expect(section.dataset['reveal']).toBe('fade-left');
    expect(section.style.getPropertyValue('--reveal-delay')).toBe('120ms');
  });

  it('reveals a focused control without waiting for scroll', () => {
    const view = TestBed.createComponent(Example);
    view.detectChanges();
    view.nativeElement.querySelector('button').focus();
    view.detectChanges();
    expect(view.nativeElement.querySelector('.reveal-pending')).toBeNull();
    expect(disconnect).toHaveBeenCalled();
  });

  it('leaves content visible when reduced motion is preferred', () => {
    vi.stubGlobal('matchMedia', () => ({ matches: true }));
    const view = TestBed.createComponent(Example);
    view.detectChanges();
    expect(view.nativeElement.querySelector('.reveal-pending')).toBeNull();
  });
});
