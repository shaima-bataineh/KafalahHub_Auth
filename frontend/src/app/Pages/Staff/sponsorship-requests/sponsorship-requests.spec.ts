import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SponsorshipRequests } from './sponsorship-requests';

describe('SponsorshipRequests', () => {
  let component: SponsorshipRequests;
  let fixture: ComponentFixture<SponsorshipRequests>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SponsorshipRequests],
    }).compileComponents();

    fixture = TestBed.createComponent(SponsorshipRequests);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
