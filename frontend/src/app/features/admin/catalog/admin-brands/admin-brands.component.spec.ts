import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminBrandsComponent } from './admin-brands.component';

describe('AdminBrandsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminBrandsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminBrandsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
