import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Sponsorships } from './sponsorships';

describe('Sponsorships', () => {
  let component: Sponsorships;
  let fixture: ComponentFixture<Sponsorships>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Sponsorships],
    }).compileComponents();

    fixture = TestBed.createComponent(Sponsorships);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
