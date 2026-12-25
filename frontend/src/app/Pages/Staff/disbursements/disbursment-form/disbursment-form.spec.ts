import { ComponentFixture, TestBed } from '@angular/core/testing';
import { DisbursmentForm } from './disbursment-form';

describe('DisbursmentForm', () => {
  let component: DisbursmentForm;
  let fixture: ComponentFixture<DisbursmentForm>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [DisbursmentForm],
    }).compileComponents();

    fixture = TestBed.createComponent(DisbursmentForm);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
