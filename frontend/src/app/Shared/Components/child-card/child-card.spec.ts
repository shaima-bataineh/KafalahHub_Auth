import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ChildCard } from './child-card';

describe('ChildCard', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
  });

  it('uses the public child id in the profile link', () => {
    const view = TestBed.createComponent(ChildCard);
    view.componentRef.setInput('child', {
      id: 17,
      firstName: 'A',
      age: 8,
      city: 'Amman',
      story: 'Reading',
      photoUrl: null,
    });
    view.detectChanges();
    expect(view.nativeElement.querySelector('a').getAttribute('href')).toBe('/children/17');
    expect(view.nativeElement.querySelector('img')).toBeNull();
  });
});
