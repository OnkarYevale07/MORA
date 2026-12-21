import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountProfileComponent } from './account-profile.component';

describe('AccountProfileComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountProfileComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AccountProfileComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
