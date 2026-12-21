import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { WishlistComponent } from './wishlist.component';

describe('WishlistComponent', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [WishlistComponent],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create', () => {
    const fixture = TestBed.createComponent(WishlistComponent);
    expect(fixture.componentInstance).toBeTruthy();
  });
});
