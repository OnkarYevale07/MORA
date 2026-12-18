import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminCategoriesComponent } from './admin-categories.component';

describe('AdminCategoriesComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminCategoriesComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminCategoriesComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
