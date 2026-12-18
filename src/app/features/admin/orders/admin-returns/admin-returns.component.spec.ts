import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminReturnsComponent } from './admin-returns.component';

describe('AdminReturnsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminReturnsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminReturnsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
