import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { OrderConfirmationComponent } from './order-confirmation.component';

describe('OrderConfirmationComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [OrderConfirmationComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(OrderConfirmationComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
