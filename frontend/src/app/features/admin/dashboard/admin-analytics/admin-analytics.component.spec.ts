import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminAnalyticsComponent } from './admin-analytics.component';

describe('AdminAnalyticsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminAnalyticsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminAnalyticsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
