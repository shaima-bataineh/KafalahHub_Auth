import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DonationsReports } from './donations-reports';

describe('DonationsReports', () => {
  let component: DonationsReports;
  let fixture: ComponentFixture<DonationsReports>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DonationsReports],
    }).compileComponents();

    fixture = TestBed.createComponent(DonationsReports);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
