import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminProductFormComponent } from './admin-product-form.component';

describe('AdminProductFormComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminProductFormComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminProductFormComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
