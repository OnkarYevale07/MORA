import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminStockAdjustmentsComponent } from './admin-stock-adjustments.component';

describe('AdminStockAdjustmentsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminStockAdjustmentsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminStockAdjustmentsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
