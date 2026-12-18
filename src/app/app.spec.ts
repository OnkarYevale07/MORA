import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { CartService } from './core/services/cart.service';
import { CatalogService } from './core/services/catalog.service';

describe('MORA E-Commerce Frontend', () => {
  beforeEach(async () => {
    localStorage.clear();
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter([])],
    }).compileComponents();
  });

  it('should create the root App shell', () => {
    const fixture = TestBed.createComponent(App);
    expect(fixture.componentInstance).toBeTruthy();
  });

  it('should filter and sort catalog products', () => {
    const catalog = TestBed.inject(CatalogService);
    const all = catalog.activeProducts();
    expect(all.length).toBeGreaterThanOrEqual(10);

    const workspace = catalog.filterProducts({ categorySlug: 'workspace', sort: 'price_asc' });
    expect(workspace.length).toBeGreaterThan(0);
    for (let i = 1; i < workspace.length; i++) {
      expect(workspace[i].price).toBeGreaterThanOrEqual(workspace[i - 1].price);
    }
  });

  it('should add item to cart, update quantity, and validate coupon', () => {
    const catalog = TestBed.inject(CatalogService);
    const cart = TestBed.inject(CartService);
    const product = catalog.activeProducts()[0];
    const variant = product.variants.find((v) => v.stock > 1)!;

    cart.addToCart(product, variant, 1, false);
    expect(cart.summary().itemCount).toBe(1);
    expect(cart.summary().subtotal).toBe(variant.price);

    const invalid = cart.applyCoupon('INVALIDCODE');
    expect(invalid.ok).toBe(false);

    const valid = cart.applyCoupon('MORA10');
    expect(valid.ok).toBe(true);
    expect(cart.summary().couponDiscount).toBeGreaterThan(0);
  });
});
