import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BrowseChildren } from './browse-children';

describe('BrowseChildren', () => {
  let component: BrowseChildren;
  let fixture: ComponentFixture<BrowseChildren>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BrowseChildren],
    }).compileComponents();

    fixture = TestBed.createComponent(BrowseChildren);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
