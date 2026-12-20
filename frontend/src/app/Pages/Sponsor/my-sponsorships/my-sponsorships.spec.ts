import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MySponsorships } from './my-sponsorships';

describe('MySponsorships', () => {
  let component: MySponsorships;
  let fixture: ComponentFixture<MySponsorships>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MySponsorships],
    }).compileComponents();

    fixture = TestBed.createComponent(MySponsorships);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
