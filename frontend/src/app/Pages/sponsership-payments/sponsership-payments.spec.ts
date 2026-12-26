import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SponsershipPayments } from './sponsership-payments';

describe('SponsershipPayments', () => {
  let component: SponsershipPayments;
  let fixture: ComponentFixture<SponsershipPayments>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SponsershipPayments],
    }).compileComponents();

    fixture = TestBed.createComponent(SponsershipPayments);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
