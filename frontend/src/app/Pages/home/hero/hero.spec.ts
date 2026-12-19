import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Hero } from './hero';

describe('Hero', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('offers a monthly and a one-time path', () => {
    const view = TestBed.createComponent(Hero);
    view.detectChanges();
    const links: NodeListOf<HTMLAnchorElement> = view.nativeElement.querySelectorAll('a');
    expect(Array.from(links, (a) => a.getAttribute('href'))).toEqual(['/children', '/donate']);
  });
});
