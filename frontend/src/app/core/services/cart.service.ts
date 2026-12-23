import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, computed, effect, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, catchError, map, of, tap } from 'rxjs';
import { CartItem, CartSummary, Coupon, DiscountType } from '../models/cart.model';
import { Product, ProductVariant } from '../models/catalog.model';
import { AuthService } from './auth.service';
import { ToastService } from './toast.service';

const FREE_SHIPPING_THRESHOLD = 1999;
const STANDARD_SHIPPING_FEE = 99;

interface CartApiResponse {
  items: CartItem[];
  summary: CartSummary;
}

interface CouponValidationResponse {
  valid: boolean;
  message: string;
  code?: string;
  discountAmount: number;
  discountType?: DiscountType;
  value?: number;
  minOrderAmount?: number;
  maxDiscountAmount?: number;
}

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);

  private readonly _items = signal<CartItem[]>([]);
  private readonly _appliedCoupon = signal<Coupon | null>(null);
  private readonly _drawerOpen = signal(false);

  readonly items = this._items.asReadonly();
  readonly appliedCoupon = this._appliedCoupon.asReadonly();
  readonly drawerOpen = this._drawerOpen.asReadonly();

  readonly summary = computed<CartSummary>(() => {
    const items = this._items();
    const itemCount = items.reduce((sum, i) => sum + i.quantity, 0);
    const subtotal = items.reduce((sum, i) => sum + i.unitPrice * i.quantity, 0);
    const productSavings = items.reduce((sum, i) => {
      if (!i.originalPrice || i.originalPrice <= i.unitPrice) return sum;
      return sum + (i.originalPrice - i.unitPrice) * i.quantity;
    }, 0);

    let couponDiscount = 0;
    const coupon = this._appliedCoupon();
    if (coupon && items.length > 0 && subtotal >= coupon.minOrderAmount) {
      if (coupon.discountType === 'percentage') {
        couponDiscount = Math.round((subtotal * coupon.value) / 100);
        if (coupon.maxDiscountAmount) {
          couponDiscount = Math.min(couponDiscount, coupon.maxDiscountAmount);
        }
      } else {
        couponDiscount = Math.min(coupon.value, subtotal);
      }
    }

    const discountedSubtotal = Math.max(0, subtotal - couponDiscount);
    const shippingFee =
      items.length === 0 || discountedSubtotal >= FREE_SHIPPING_THRESHOLD
        ? 0
        : STANDARD_SHIPPING_FEE;

    const taxAmount = items.reduce((sum, i) => {
      const lineTotal = i.unitPrice * i.quantity;
      const tax = lineTotal - lineTotal / (1 + i.taxRatePercent / 100);
      return sum + Math.round(tax);
    }, 0);

    const total = discountedSubtotal + shippingFee;
    const amountToFreeShipping = Math.max(0, FREE_SHIPPING_THRESHOLD - discountedSubtotal);

    return {
      itemCount,
      subtotal,
      productSavings,
      couponDiscount,
      shippingFee,
      taxAmount,
      total,
      freeShippingThreshold: FREE_SHIPPING_THRESHOLD,
      amountToFreeShipping,
    };
  });

  constructor() {
    effect(() => {
      if (this.auth.isAuthenticated()) {
        this.loadServerCart();
      } else {
        this._items.set([]);
        this._appliedCoupon.set(null);
        this.persistCart();
      }
    });
  }

  loadServerCart(): void {
    const code = this._appliedCoupon()?.code;
    const params = code ? new HttpParams().set('couponCode', code) : undefined;
    this.http.get<CartApiResponse>('/api/v1/cart', { params }).subscribe({
      next: (res) => this.applyServerCart(res),
    });
  }

  openDrawer(): void {
    if (!this.auth.isAuthenticated()) {
      return;
    }
    this._drawerOpen.set(true);
  }

  closeDrawer(): void {
    this._drawerOpen.set(false);
  }

  addToCart(product: Product, variant: ProductVariant, quantity = 1, openDrawer = false): boolean {
    if (!this.auth.isAuthenticated()) {
      this.toast.info('Sign in required', 'Please sign in to add items to your bag.');
      this.router.navigate(['/auth/login']);
      return false;
    }

    if (variant.stock <= 0) {
      this.toast.error('Out of stock', `${product.name} (${variant.name}) is currently unavailable.`);
      return false;
    }

    this.http
      .post<CartApiResponse>('/api/v1/cart/items', {
        productId: Number(product.id),
        variantId: Number(variant.id),
        quantity,
      })
      .subscribe({
        next: (res) => {
          this.applyServerCart(res);
          this.toast.success('Added to bag', `${product.name} (${variant.name})`);
          if (openDrawer) this._drawerOpen.set(true);
        },
      });
    return true;
  }

  updateQuantity(itemId: string, quantity: number): void {
    if (quantity <= 0) {
      this.removeItem(itemId);
      return;
    }

    if (this.auth.isAuthenticated() && Number(itemId) > 0) {
      this.http.put<CartApiResponse>(`/api/v1/cart/items/${itemId}`, { quantity }).subscribe({
        next: (res) => this.applyServerCart(res),
      });
      return;
    }

    this._items.update((list) =>
      list.map((i) =>
        i.id === itemId ? { ...i, quantity: Math.min(quantity, i.maxStock) } : i
      )
    );
    this.persistCart();
  }

  removeItem(itemId: string): void {
    if (this.auth.isAuthenticated() && Number(itemId) > 0) {
      this.http.delete<CartApiResponse>(`/api/v1/cart/items/${itemId}`).subscribe({
        next: (res) => {
          this.applyServerCart(res);
          this.toast.info('Removed from bag');
        },
      });
      return;
    }

    this._items.update((list) => list.filter((i) => i.id !== itemId));
    this.persistCart();
    this.toast.info('Removed from bag');
  }

  clearCart(): void {
    if (this.auth.isAuthenticated()) {
      this.http.delete('/api/v1/cart').subscribe();
    }
    this._items.set([]);
    this._appliedCoupon.set(null);
    this.persistCart();
  }

  applyCouponAsync(
    rawCode: string,
    availableCoupons: Coupon[] = []
  ): Observable<{ ok: boolean; message: string }> {
    const code = rawCode.trim().toUpperCase();
    if (!code) {
      return of({ ok: false, message: 'Please enter a coupon code.' });
    }

    return this.http
      .post<CouponValidationResponse>('/api/v1/cart/validate-coupon', {
        code,
        subtotal: this.summary().subtotal,
      })
      .pipe(
        map((res) => {
          if (!res.valid) {
            this.toast.error('Coupon invalid', res.message);
            return { ok: false, message: res.message };
          }

          const matched = availableCoupons.find((c) => c.code.toUpperCase() === code);
          this._appliedCoupon.set(
            matched ?? {
              id: 'applied',
              code: res.code ?? code,
              description: res.message,
              discountType: res.discountType ?? 'fixed',
              value: res.value ?? res.discountAmount,
              minOrderAmount: res.minOrderAmount ?? 0,
              maxDiscountAmount: res.maxDiscountAmount,
              validFrom: new Date().toISOString(),
              validUntil: new Date(Date.now() + 86400000).toISOString(),
              usageLimit: 1,
              usedCount: 0,
              active: true,
            }
          );
          this.toast.success('Coupon applied', res.message);
          return { ok: true, message: res.message };
        }),
        catchError(() => of({ ok: false, message: 'Could not validate coupon. Please try again.' }))
      );
  }

  removeCoupon(): void {
    this._appliedCoupon.set(null);
    this.toast.info('Coupon removed');
  }

  private applyServerCart(res: CartApiResponse): void {
    const normalized = res.items.map((i) => ({
      ...i,
      id: String(i.id),
      productId: String(i.productId),
      variantId: String(i.variantId),
    }));
    this._items.set(normalized);
  }

  private persistCart(): void {
    // Cart is persisted server-side; no client web storage used.
  }
}
