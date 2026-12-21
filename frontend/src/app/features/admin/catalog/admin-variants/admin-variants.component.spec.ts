import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminVariantsComponent } from './admin-variants.component';

describe('AdminVariantsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminVariantsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminVariantsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
