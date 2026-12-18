import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { ProductDetailsComponent } from './product-details.component';

describe('ProductDetailsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ProductDetailsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(ProductDetailsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
