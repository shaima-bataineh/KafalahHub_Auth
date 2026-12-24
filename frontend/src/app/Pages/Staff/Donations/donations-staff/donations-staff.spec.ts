import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DonationsStaff } from './donations-staff';

describe('DonationsStaff', () => {
  let component: DonationsStaff;
  let fixture: ComponentFixture<DonationsStaff>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DonationsStaff],
    }).compileComponents();

    fixture = TestBed.createComponent(DonationsStaff);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
