import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminOrdersComponent } from './admin-orders.component';

describe('AdminOrdersComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminOrdersComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminOrdersComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
