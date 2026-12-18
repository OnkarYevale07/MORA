import { Injectable, computed, signal } from '@angular/core';
import {
  MOCK_BRANDS,
  MOCK_CATEGORIES,
  MOCK_PRODUCTS,
  MOCK_REVIEWS,
} from '../data/mock-catalog.data';
import { MOCK_INVENTORY_ADJUSTMENTS } from '../data/mock-admin.data';
import { InventoryAdjustment } from '../models/admin.model';
import { Brand, Category, Product, ProductFilterState } from '../models/catalog.model';
import { Review, ReviewStatus } from '../models/review.model';

const RECENT_SEARCHES_KEY = 'mora_recent_searches';
const RECENTLY_VIEWED_KEY = 'mora_recently_viewed';

@Injectable({ providedIn: 'root' })
export class CatalogService {
  private readonly _products = signal<Product[]>(structuredClone(MOCK_PRODUCTS));
  private readonly _categories = signal<Category[]>(structuredClone(MOCK_CATEGORIES));
  private readonly _brands = signal<Brand[]>(structuredClone(MOCK_BRANDS));
  private readonly _reviews = signal<Review[]>(structuredClone(MOCK_REVIEWS));
  private readonly _adjustments = signal<InventoryAdjustment[]>(
    structuredClone(MOCK_INVENTORY_ADJUSTMENTS)
  );

  private readonly _recentSearches = signal<string[]>(this.loadStringList(RECENT_SEARCHES_KEY));
  private readonly _recentlyViewedIds = signal<string[]>(this.loadStringList(RECENTLY_VIEWED_KEY));

  readonly products = this._products.asReadonly();
  readonly activeProducts = computed(() =>
    this._products().filter((p) => p.status === 'active')
  );
  readonly categories = this._categories.asReadonly();
  readonly brands = this._brands.asReadonly();
  readonly reviews = this._reviews.asReadonly();
  readonly adjustments = this._adjustments.asReadonly();
  readonly recentSearches = this._recentSearches.asReadonly();

  readonly recentlyViewedProducts = computed(() => {
    const map = new Map(this.activeProducts().map((p) => [p.id, p]));
    return this._recentlyViewedIds()
      .map((id) => map.get(id))
      .filter((p): p is Product => Boolean(p));
  });

  readonly featuredProducts = computed(() =>
    this.activeProducts().filter((p) => p.featured)
  );
  readonly bestSellers = computed(() =>
    this.activeProducts().filter((p) => p.isBestSeller)
  );
  readonly newArrivals = computed(() =>
    this.activeProducts().filter((p) => p.isNewArrival)
  );

  getProductByIdOrSlug(idOrSlug: string): Product | undefined {
    return this._products().find((p) => p.id === idOrSlug || p.slug === idOrSlug);
  }

  getCategoryBySlug(slug: string): Category | undefined {
    return this._categories().find((c) => c.slug === slug);
  }

  filterProducts(filter: ProductFilterState): Product[] {
    let list = [...this.activeProducts()];

    if (filter.query?.trim()) {
      const q = filter.query.trim().toLowerCase();
      list = list.filter(
        (p) =>
          p.name.toLowerCase().includes(q) ||
          p.brandName.toLowerCase().includes(q) ||
          p.categoryName.toLowerCase().includes(q) ||
          p.sku.toLowerCase().includes(q) ||
          p.shortDescription.toLowerCase().includes(q) ||
          p.tags.some((t) => t.toLowerCase().includes(q))
      );
    }

    if (filter.categorySlug) {
      list = list.filter((p) => p.categorySlug === filter.categorySlug);
    }

    if (filter.brandIds && filter.brandIds.length > 0) {
      const set = new Set(filter.brandIds);
      list = list.filter((p) => set.has(p.brandId));
    }

    if (filter.minPrice !== undefined && filter.minPrice > 0) {
      list = list.filter((p) => p.price >= filter.minPrice!);
    }

    if (filter.maxPrice !== undefined && filter.maxPrice > 0) {
      list = list.filter((p) => p.price <= filter.maxPrice!);
    }

    if (filter.minRating !== undefined && filter.minRating > 0) {
      list = list.filter((p) => p.rating >= filter.minRating!);
    }

    if (filter.inStockOnly) {
      list = list.filter((p) => p.stock > 0 && p.variants.some((v) => v.active && v.stock > 0));
    }

    switch (filter.sort) {
      case 'price_asc':
        list.sort((a, b) => a.price - b.price);
        break;
      case 'price_desc':
        list.sort((a, b) => b.price - a.price);
        break;
      case 'rating':
        list.sort((a, b) => b.rating - a.rating || b.reviewCount - a.reviewCount);
        break;
      case 'newest':
        list.sort((a, b) => b.createdAt.localeCompare(a.createdAt));
        break;
      default:
        list.sort((a, b) => Number(b.featured) - Number(a.featured) || b.reviewCount - a.reviewCount);
        break;
    }

    return list;
  }

  getSuggestions(term: string, limit = 6): Product[] {
    const q = term.trim().toLowerCase();
    if (!q) return [];
    return this.activeProducts()
      .filter(
        (p) =>
          p.name.toLowerCase().includes(q) ||
          p.brandName.toLowerCase().includes(q) ||
          p.categoryName.toLowerCase().includes(q) ||
          p.sku.toLowerCase().includes(q)
      )
      .slice(0, limit);
  }

  recordSearch(term: string): void {
    const clean = term.trim();
    if (!clean) return;
    const updated = [clean, ...this._recentSearches().filter((t) => t.toLowerCase() !== clean.toLowerCase())].slice(0, 6);
    this._recentSearches.set(updated);
    this.saveStringList(RECENT_SEARCHES_KEY, updated);
  }

  clearRecentSearches(): void {
    this._recentSearches.set([]);
    this.saveStringList(RECENT_SEARCHES_KEY, []);
  }

  recordProductView(productId: string): void {
    const current = this._recentlyViewedIds();
    if (current[0] === productId) return;
    const updated = [productId, ...current.filter((id) => id !== productId)].slice(0, 6);
    this._recentlyViewedIds.set(updated);
    this.saveStringList(RECENTLY_VIEWED_KEY, updated);
  }

  getReviewsForProduct(productId: string): Review[] {
    return this._reviews().filter((r) => r.productId === productId && r.status === 'published');
  }

  addReview(review: Omit<Review, 'id' | 'helpfulCount' | 'status' | 'createdAt'>): void {
    const newReview: Review = {
      ...review,
      id: `rev-${Date.now()}`,
      helpfulCount: 0,
      status: 'published',
      createdAt: new Date().toISOString(),
    };
    this._reviews.update((list) => [newReview, ...list]);
    this._products.update((products) =>
      products.map((p) => {
        if (p.id !== review.productId) return p;
        const count = p.reviewCount + 1;
        const rating = Number(((p.rating * p.reviewCount + review.rating) / count).toFixed(1));
        return { ...p, reviewCount: count, rating };
      })
    );
  }

  updateReviewStatus(reviewId: string, status: ReviewStatus): void {
    this._reviews.update((list) =>
      list.map((r) => (r.id === reviewId ? { ...r, status } : r))
    );
  }

  // Admin Catalog Mutations
  saveProduct(product: Product): void {
    const exists = this._products().some((p) => p.id === product.id);
    const totalStock = product.variants.reduce((sum, v) => sum + (v.active ? v.stock : 0), 0);
    const normalized: Product = { ...product, stock: totalStock };
    if (exists) {
      this._products.update((list) => list.map((p) => (p.id === normalized.id ? normalized : p)));
    } else {
      this._products.update((list) => [normalized, ...list]);
    }
  }

  deleteProduct(productId: string): void {
    this._products.update((list) => list.filter((p) => p.id !== productId));
  }

  adjustVariantStock(
    productId: string,
    variantId: string,
    change: number,
    reason: InventoryAdjustment['reason'],
    notes: string,
    performedBy = 'Admin User'
  ): void {
    const product = this._products().find((p) => p.id === productId);
    const variant = product?.variants.find((v) => v.id === variantId);
    if (!product || !variant) return;

    const previousStock = variant.stock;
    const newStock = Math.max(0, previousStock + change);
    const actualChange = newStock - previousStock;

    this._products.update((list) =>
      list.map((p) => {
        if (p.id !== productId) return p;
        const variants = p.variants.map((v) =>
          v.id === variantId ? { ...v, stock: newStock } : v
        );
        const stock = variants.reduce((sum, v) => sum + (v.active ? v.stock : 0), 0);
        return { ...p, variants, stock };
      })
    );

    const log: InventoryAdjustment = {
      id: `adj-${Date.now()}`,
      productId: product.id,
      productName: product.name,
      variantId: variant.id,
      sku: variant.sku,
      variantLabel: variant.name,
      previousStock,
      change: actualChange,
      newStock,
      reason,
      notes,
      performedBy,
      createdAt: new Date().toISOString(),
    };
    this._adjustments.update((list) => [log, ...list]);
  }

  saveCategory(category: Category): void {
    const exists = this._categories().some((c) => c.id === category.id);
    if (exists) {
      this._categories.update((list) => list.map((c) => (c.id === category.id ? category : c)));
    } else {
      this._categories.update((list) => [...list, category]);
    }
  }

  deleteCategory(id: string): void {
    this._categories.update((list) => list.filter((c) => c.id !== id));
  }

  saveBrand(brand: Brand): void {
    const exists = this._brands().some((b) => b.id === brand.id);
    if (exists) {
      this._brands.update((list) => list.map((b) => (b.id === brand.id ? brand : b)));
    } else {
      this._brands.update((list) => [...list, brand]);
    }
  }

  deleteBrand(id: string): void {
    this._brands.update((list) => list.filter((b) => b.id !== id));
  }

  private loadStringList(key: string): string[] {
    try {
      const raw = localStorage.getItem(key);
      return raw ? JSON.parse(raw) : [];
    } catch {
      return [];
    }
  }

  private saveStringList(key: string, items: string[]): void {
    try {
      localStorage.setItem(key, JSON.stringify(items));
    } catch {
      // Ignore storage quota errors in demo mode
    }
  }
}
