import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminTaxComponent } from './admin-tax.component';

describe('AdminTaxComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminTaxComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminTaxComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
