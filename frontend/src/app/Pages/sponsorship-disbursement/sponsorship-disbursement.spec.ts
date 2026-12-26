import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SponsorshipDisbursement } from './sponsorship-disbursement';

describe('SponsorshipDisbursement', () => {
  let component: SponsorshipDisbursement;
  let fixture: ComponentFixture<SponsorshipDisbursement>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SponsorshipDisbursement],
    }).compileComponents();

    fixture = TestBed.createComponent(SponsorshipDisbursement);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
