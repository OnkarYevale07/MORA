import { Injectable, computed, inject, signal } from '@angular/core';
import { CatalogService } from './catalog.service';
import { ToastService } from './toast.service';

const WISHLIST_KEY = 'mora_wishlist';

@Injectable({ providedIn: 'root' })
export class WishlistService {
  private readonly catalog = inject(CatalogService);
  private readonly toast = inject(ToastService);

  private readonly _productIds = signal<string[]>(this.loadWishlist());
  readonly productIds = this._productIds.asReadonly();

  readonly products = computed(() => {
    const ids = new Set(this._productIds());
    return this.catalog.activeProducts().filter((p) => ids.has(p.id));
  });

  readonly count = computed(() => this.products().length);

  isWishlisted(productId: string): boolean {
    return this._productIds().includes(productId);
  }

  toggle(productId: string, productName?: string): void {
    if (this.isWishlisted(productId)) {
      this._productIds.update((list) => list.filter((id) => id !== productId));
      this.toast.info('Removed from wishlist', productName);
    } else {
      this._productIds.update((list) => [productId, ...list]);
      this.toast.success('Saved to wishlist', productName);
    }
    this.persist();
  }

  remove(productId: string): void {
    this._productIds.update((list) => list.filter((id) => id !== productId));
    this.persist();
  }

  private loadWishlist(): string[] {
    try {
      const raw = localStorage.getItem(WISHLIST_KEY);
      return raw ? JSON.parse(raw) : ['prod-105', 'prod-109'];
    } catch {
      return ['prod-105', 'prod-109'];
    }
  }

  private persist(): void {
    try {
      localStorage.setItem(WISHLIST_KEY, JSON.stringify(this._productIds()));
    } catch {
      // Ignore storage errors
    }
  }
}
