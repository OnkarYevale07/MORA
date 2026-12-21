import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { AdminPromotionsComponent } from './admin-promotions.component';

describe('AdminPromotionsComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AdminPromotionsComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(AdminPromotionsComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
