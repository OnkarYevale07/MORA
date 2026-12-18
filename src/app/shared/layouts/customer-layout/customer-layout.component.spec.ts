import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { CustomerLayoutComponent } from './customer-layout.component';

describe('CustomerLayoutComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [CustomerLayoutComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(CustomerLayoutComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
