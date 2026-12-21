import { Injectable, computed, inject, signal } from '@angular/core';
import { MOCK_COUPONS } from '../data/mock-orders.data';
import { CartItem, CartSummary, Coupon } from '../models/cart.model';
import { Product, ProductVariant } from '../models/catalog.model';
import { ToastService } from './toast.service';

const CART_STORAGE_KEY = 'mora_cart';
const FREE_SHIPPING_THRESHOLD = 1999;
const STANDARD_SHIPPING_FEE = 99;

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly toast = inject(ToastService);

  private readonly _items = signal<CartItem[]>(this.loadCart());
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
    if (coupon && subtotal >= coupon.minOrderAmount) {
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

    // GST is inclusive in listed prices; show estimated included tax breakdown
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

  openDrawer(): void {
    this._drawerOpen.set(true);
  }

  closeDrawer(): void {
    this._drawerOpen.set(false);
  }

  addToCart(product: Product, variant: ProductVariant, quantity = 1, openDrawer = true): void {
    if (variant.stock <= 0) {
      this.toast.error('Out of stock', `${product.name} (${variant.name}) is currently unavailable.`);
      return;
    }

    const existing = this._items().find(
      (i) => i.productId === product.id && i.variantId === variant.id
    );

    if (existing) {
      const nextQty = Math.min(existing.quantity + quantity, variant.stock);
      if (nextQty === existing.quantity) {
        this.toast.warning('Stock limit reached', `Only ${variant.stock} units available.`);
        return;
      }
      this._items.update((list) =>
        list.map((i) => (i.id === existing.id ? { ...i, quantity: nextQty } : i))
      );
    } else {
      const newItem: CartItem = {
        id: `${product.id}_${variant.id}`,
        productId: product.id,
        variantId: variant.id,
        sku: variant.sku,
        name: product.name,
        brandName: product.brandName,
        variantLabel: variant.name,
        imageUrl: product.images[0] ?? '',
        unitPrice: variant.price,
        originalPrice: variant.originalPrice,
        quantity: Math.min(quantity, variant.stock),
        maxStock: variant.stock,
        taxRatePercent: product.taxRatePercent,
      };
      this._items.update((list) => [...list, newItem]);
    }

    this.persistCart();
    this.toast.success('Added to bag', `${product.name} (${variant.name})`);
    if (openDrawer) {
      this._drawerOpen.set(true);
    }
  }

  updateQuantity(itemId: string, quantity: number): void {
    if (quantity <= 0) {
      this.removeItem(itemId);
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
    this._items.update((list) => list.filter((i) => i.id !== itemId));
    this.persistCart();
    this.toast.info('Removed from bag');
  }

  clearCart(): void {
    this._items.set([]);
    this._appliedCoupon.set(null);
    this.persistCart();
  }

  applyCoupon(rawCode: string, availableCoupons: Coupon[] = MOCK_COUPONS): { ok: boolean; message: string } {
    const code = rawCode.trim().toUpperCase();
    if (!code) {
      return { ok: false, message: 'Please enter a coupon code.' };
    }
    const coupon = availableCoupons.find((c) => c.code.toUpperCase() === code);
    if (!coupon) {
      return { ok: false, message: `Coupon "${code}" was not found.` };
    }
    if (!coupon.active || new Date(coupon.validUntil) < new Date()) {
      return { ok: false, message: `Coupon "${code}" has expired or is inactive.` };
    }
    if (this.summary().subtotal < coupon.minOrderAmount) {
      return {
        ok: false,
        message: `Minimum order of ₹${coupon.minOrderAmount.toLocaleString('en-IN')} required for ${code}.`,
      };
    }
    this._appliedCoupon.set(coupon);
    this.toast.success('Coupon applied', `${coupon.code}: ${coupon.description}`);
    return { ok: true, message: `Applied ${coupon.code}` };
  }

  removeCoupon(): void {
    this._appliedCoupon.set(null);
    this.toast.info('Coupon removed');
  }

  private loadCart(): CartItem[] {
    try {
      const raw = localStorage.getItem(CART_STORAGE_KEY);
      return raw ? JSON.parse(raw) : [];
    } catch {
      return [];
    }
  }

  private persistCart(): void {
    try {
      localStorage.setItem(CART_STORAGE_KEY, JSON.stringify(this._items()));
    } catch {
      // Ignore storage errors
    }
  }
}
