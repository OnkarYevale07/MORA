import { HttpClient } from '@angular/common/http';
import { Injectable, computed, effect, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Product } from '../models/catalog.model';
import { AuthService } from './auth.service';
import { CatalogService } from './catalog.service';
import { ToastService } from './toast.service';

@Injectable({ providedIn: 'root' })
export class WishlistService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);
  private readonly catalog = inject(CatalogService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);

  private readonly _productIds = signal<string[]>([]);
  private readonly _products = signal<Product[]>([]);
  readonly productIds = this._productIds.asReadonly();
  readonly products = this._products.asReadonly();

  readonly count = computed(() => this._productIds().length);

  constructor() {
    effect(() => {
      if (this.auth.isAuthenticated()) {
        this.loadServerWishlist();
      } else {
        this._productIds.set([]);
        this._products.set([]);
        this.persist();
      }
    });
  }

  loadServerWishlist(): void {
    this.http.get<Product[]>('/api/v1/wishlist').subscribe({
      next: (list) => {
        const normalized = list.map((p) => ({
          ...p,
          id: String(p.id),
          brandId: String(p.brandId),
          categoryId: String(p.categoryId),
          variants: (p.variants ?? []).map((v) => ({ ...v, id: String(v.id) })),
        }));
        this._products.set(normalized);
        this._productIds.set(normalized.map((p) => p.id));
        this.persist();
      },
    });
  }

  isWishlisted(productId: string): boolean {
    return this._productIds().includes(String(productId));
  }

  toggle(productId: string, productName?: string): void {
    const pid = String(productId);
    if (!this.auth.isAuthenticated()) {
      return;
    }

    this.http.post<{ wishlisted: boolean }>(`/api/v1/wishlist/${pid}/toggle`, {}).subscribe({
      next: (res) => {
        if (res.wishlisted) {
          this._productIds.update((list) => (list.includes(pid) ? list : [pid, ...list]));
          this.loadServerWishlist();
          this.toast.success('Saved to wishlist', productName);
        } else {
          this._productIds.update((list) => list.filter((id) => id !== pid));
          this._products.update((list) => list.filter((p) => p.id !== pid));
          this.toast.info('Removed from wishlist', productName);
        }
        this.persist();
      },
    });
  }

  remove(productId: string): void {
    const pid = String(productId);
    if (!this.auth.isAuthenticated()) {
      return;
    }
    this.http.delete(`/api/v1/wishlist/${pid}`).subscribe();
    this._productIds.update((list) => list.filter((id) => id !== pid));
    this._products.update((list) => list.filter((p) => p.id !== pid));
    this.persist();
  }

  private persist(): void {
    // Wishlist is persisted server-side; no client web storage used.
  }
}
