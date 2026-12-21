import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminCustomersComponent } from './admin-customers.component';

describe('AdminCustomersComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminCustomersComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminCustomersComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
