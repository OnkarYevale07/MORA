import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminProductsComponent } from './admin-products.component';

describe('AdminProductsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminProductsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminProductsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
