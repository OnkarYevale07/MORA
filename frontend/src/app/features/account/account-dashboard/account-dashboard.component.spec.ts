import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountDashboardComponent } from './account-dashboard.component';

describe('AccountDashboardComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountDashboardComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AccountDashboardComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
