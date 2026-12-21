import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AccountLayoutComponent } from './account-layout.component';

describe('AccountLayoutComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AccountLayoutComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AccountLayoutComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
