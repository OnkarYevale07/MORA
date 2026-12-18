import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountOrdersComponent } from './account-orders.component';

describe('AccountOrdersComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountOrdersComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AccountOrdersComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
