import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { LoadingSkeletonComponent } from './loading-skeleton.component';

describe('LoadingSkeletonComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [LoadingSkeletonComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(LoadingSkeletonComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
