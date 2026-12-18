import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountAddressesComponent } from './account-addresses.component';

describe('AccountAddressesComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountAddressesComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AccountAddressesComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
