import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { StarRatingComponent } from './star-rating.component';

describe('StarRatingComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [StarRatingComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(StarRatingComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
