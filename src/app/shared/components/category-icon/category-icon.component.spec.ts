import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CategoryIconComponent } from './category-icon.component';

describe('CategoryIconComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CategoryIconComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(CategoryIconComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
