import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SponsorDashboard } from './sponsor-dashboard';

describe('SponsorDashboard', () => {
  let component: SponsorDashboard;
  let fixture: ComponentFixture<SponsorDashboard>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SponsorDashboard],
    }).compileComponents();

    fixture = TestBed.createComponent(SponsorDashboard);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
