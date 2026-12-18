import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminCouponsComponent } from './admin-coupons.component';

describe('AdminCouponsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminCouponsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminCouponsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
