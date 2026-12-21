import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountOrderTrackingComponent } from './account-order-tracking.component';

describe('AccountOrderTrackingComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountOrderTrackingComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AccountOrderTrackingComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
