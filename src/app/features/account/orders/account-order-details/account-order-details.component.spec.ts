import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountOrderDetailsComponent } from './account-order-details.component';

describe('AccountOrderDetailsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountOrderDetailsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AccountOrderDetailsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
