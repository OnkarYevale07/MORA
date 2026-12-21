import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminShippingComponent } from './admin-shipping.component';

describe('AdminShippingComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminShippingComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminShippingComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
