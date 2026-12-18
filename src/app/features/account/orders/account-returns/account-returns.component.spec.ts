import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountReturnsComponent } from './account-returns.component';

describe('AccountReturnsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountReturnsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AccountReturnsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
