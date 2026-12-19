import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { Home } from './home';

describe('Home', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('takes each cause to its donation category', () => {
    const view = TestBed.createComponent(Home);
    view.detectChanges();
    const cards: NodeListOf<HTMLAnchorElement> = view.nativeElement.querySelectorAll('.cause-card');
    expect(Array.from(cards, (a) => a.getAttribute('href'))).toEqual([
      '/donate?category=1',
      '/donate?category=2',
      '/donate?category=3',
    ]);
  });
});
