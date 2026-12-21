import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminOrderDetailsComponent } from './admin-order-details.component';

describe('AdminOrderDetailsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminOrderDetailsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminOrderDetailsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
