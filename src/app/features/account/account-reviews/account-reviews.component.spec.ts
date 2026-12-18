import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountReviewsComponent } from './account-reviews.component';

describe('AccountReviewsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountReviewsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AccountReviewsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
