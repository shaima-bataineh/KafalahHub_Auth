import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NeedCategories } from './need-categories';

describe('NeedCategories', () => {
  let component: NeedCategories;
  let fixture: ComponentFixture<NeedCategories>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NeedCategories],
    }).compileComponents();

    fixture = TestBed.createComponent(NeedCategories);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
