import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, map, tap } from 'rxjs';
import { InventoryAdjustment } from '../models/admin.model';
import { Brand, Category, Product, ProductFilterState } from '../models/catalog.model';
import { Review, ReviewStatus } from '../models/review.model';
import { AuthService } from './auth.service';
import { ToastService } from './toast.service';

const RECENT_SEARCHES_KEY = 'mora_recent_searches';
const RECENTLY_VIEWED_KEY = 'mora_recently_viewed';

export interface PagedResponse<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
}

@Injectable({ providedIn: 'root' })
export class CatalogService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);

  private readonly _products = signal<Product[]>([]);
  private readonly _categories = signal<Category[]>([]);
  private readonly _brands = signal<Brand[]>([]);
  private readonly _reviews = signal<Review[]>([]);
  private readonly _adjustments = signal<InventoryAdjustment[]>([]);
  private readonly loadedReviewProducts = new Set<string>();
  private productsLoadedMode: 'none' | 'public' | 'admin' = 'none';
  private categoriesLoaded = false;
  private brandsLoaded = false;
  private allReviewsLoaded = false;
  private adjustmentsLoaded = false;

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

  loadCatalog(): void {
    this.loadProducts(this.auth.isAdmin());
    this.loadCategories();
    this.loadBrands();
  }

  ensureCatalogLoaded(includeInactive = this.auth.isAdmin()): void {
    this.ensureProductsLoaded(includeInactive);
    this.ensureCategoriesLoaded();
    this.ensureBrandsLoaded();
  }

  ensureProductsLoaded(includeInactive = false): void {
    const neededMode = includeInactive ? 'admin' : 'public';
    if (
      this.productsLoadedMode === 'admin' ||
      (this.productsLoadedMode === 'public' && neededMode === 'public')
    ) {
      return;
    }
    this.loadProducts(includeInactive);
  }

  ensureCategoriesLoaded(): void {
    if (this.categoriesLoaded) return;
    this.loadCategories();
  }

  ensureBrandsLoaded(): void {
    if (this.brandsLoaded) return;
    this.loadBrands();
  }

  ensureAllReviewsLoaded(): void {
    if (this.allReviewsLoaded) return;
    this.loadAllReviews();
  }

  ensureAdjustmentsLoaded(): void {
    if (this.adjustmentsLoaded) return;
    this.loadAdjustments();
  }

  loadProducts(includeInactive = false): void {
    this.productsLoadedMode = includeInactive ? 'admin' : 'public';
    const params = new HttpParams()
      .set('pageSize', '100')
      .set('includeInactive', String(includeInactive));

    this.http.get<PagedResponse<Product>>('/api/v1/products', { params }).subscribe({
      next: (res) => this._products.set(res.items.map((p) => this.normalizeProduct(p))),
      error: () => {
        this.productsLoadedMode = 'none';
      },
    });
  }

  loadCategories(): void {
    this.categoriesLoaded = true;
    this.http.get<Category[]>('/api/v1/categories').subscribe({
      next: (list) => this._categories.set(list.map((c) => this.normalizeCategory(c))),
      error: () => {
        this.categoriesLoaded = false;
      },
    });
  }

  loadBrands(): void {
    this.brandsLoaded = true;
    this.http.get<Brand[]>('/api/v1/brands').subscribe({
      next: (list) => this._brands.set(list.map((b) => ({ ...b, id: String(b.id) }))),
      error: () => {
        this.brandsLoaded = false;
      },
    });
  }

  loadAllReviews(): void {
    this.allReviewsLoaded = true;
    this.http.get<Review[]>('/api/v1/reviews').subscribe({
      next: (list) => this._reviews.set(list.map((r) => this.normalizeReview(r))),
      error: () => {
        this.allReviewsLoaded = false;
      },
    });
  }

  loadAdjustments(): void {
    this.adjustmentsLoaded = true;
    this.http.get<InventoryAdjustment[]>('/api/v1/inventory/adjustments').subscribe({
      next: (list) =>
        this._adjustments.set(
          list.map((a) => ({
            ...a,
            id: String(a.id),
            productId: String(a.productId),
            variantId: String(a.variantId),
          }))
        ),
      error: () => {
        this.adjustmentsLoaded = false;
      },
    });
  }

  fetchProductByIdOrSlug(idOrSlug: string): Observable<Product> {
    return this.http
      .get<Product>(`/api/v1/products/${encodeURIComponent(idOrSlug)}`)
      .pipe(
        map((p) => this.normalizeProduct(p)),
        tap((normalized) => {
          this._products.update((list) =>
            list.some((x) => x.id === normalized.id)
              ? list.map((x) => (x.id === normalized.id ? normalized : x))
              : [normalized, ...list]
          );
        })
      );
  }

  fetchProductsPage(
    filter: ProductFilterState & { page?: number; pageSize?: number; includeInactive?: boolean }
  ): Observable<PagedResponse<Product>> {
    let params = new HttpParams()
      .set('page', String(filter.page ?? 1))
      .set('pageSize', String(filter.pageSize ?? 12))
      .set('includeInactive', String(filter.includeInactive ?? false));

    if (filter.query?.trim()) {
      params = params.set('query', filter.query.trim());
    }
    if (filter.categorySlug) {
      params = params.set('categorySlug', filter.categorySlug);
    }
    if (filter.brandIds && filter.brandIds.length > 0) {
      for (const brandId of filter.brandIds) {
        params = params.append('brandIds', String(brandId));
      }
    }
    if (filter.minPrice !== undefined && filter.minPrice > 0) {
      params = params.set('minPrice', String(filter.minPrice));
    }
    if (filter.maxPrice !== undefined && filter.maxPrice > 0) {
      params = params.set('maxPrice', String(filter.maxPrice));
    }
    if (filter.minRating !== undefined && filter.minRating > 0) {
      params = params.set('minRating', String(filter.minRating));
    }
    if (filter.minDiscount !== undefined && filter.minDiscount > 0) {
      params = params.set('minDiscount', String(filter.minDiscount));
    }
    if (filter.inStockOnly) {
      params = params.set('inStockOnly', 'true');
    }
    if (filter.sort) {
      params = params.set('sort', filter.sort);
    }

    return this.http.get<PagedResponse<Product>>('/api/v1/products', { params }).pipe(
      map((res) => ({
        ...res,
        items: res.items.map((p) => this.normalizeProduct(p)),
      }))
    );
  }

  fetchSuggestions(term: string, limit = 5): Observable<Product[]> {
    const clean = term.trim();
    const params = new HttpParams().set('term', clean).set('limit', String(limit));
    return this.http
      .get<Product[]>('/api/v1/products/suggestions', { params })
      .pipe(map((list) => list.map((p) => this.normalizeProduct(p))));
  }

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
      const set = new Set(filter.brandIds.map(String));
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
    const normalizedId = String(productId);
    const current = this._recentlyViewedIds();
    if (current[0] === normalizedId) return;
    const updated = [normalizedId, ...current.filter((id) => id !== normalizedId)].slice(0, 6);
    this._recentlyViewedIds.set(updated);
    this.saveStringList(RECENTLY_VIEWED_KEY, updated);
  }

  getReviewsForProduct(productId: string): Review[] {
    const pid = String(productId);
    if (!this.loadedReviewProducts.has(pid) && Number(pid) > 0) {
      this.loadedReviewProducts.add(pid);
      this.http.get<Review[]>(`/api/v1/products/${pid}/reviews`).subscribe({
        next: (list) => {
          const normalized = list.map((r) => this.normalizeReview(r));
          this._reviews.update((existing) => [
            ...normalized,
            ...existing.filter((r) => r.productId !== pid),
          ]);
        },
      });
    }
    return this._reviews().filter((r) => r.productId === pid && r.status === 'published');
  }

  addReview(review: Omit<Review, 'id' | 'helpfulCount' | 'status' | 'createdAt'>): void {
    if (!this.auth.isAuthenticated()) {
      this.toast.info('Sign in required', 'Please sign in to submit a review.');
      this.router.navigate(['/auth/login']);
      return;
    }
    this.http
      .post<Review>(`/api/v1/products/${review.productId}/reviews`, {
        rating: review.rating,
        title: review.title,
        comment: review.comment,
      })
      .subscribe({
        next: (created) => {
          const normalized = this.normalizeReview(created);
          this._reviews.update((list) => [normalized, ...list]);
          this._products.update((products) =>
            products.map((p) => {
              if (p.id !== normalized.productId) return p;
              const count = p.reviewCount + 1;
              const rating = Number(((p.rating * p.reviewCount + review.rating) / count).toFixed(1));
              return { ...p, reviewCount: count, rating };
            })
          );
          this.toast.success('Review submitted');
        },
      });
  }

  updateReviewStatus(reviewId: string, status: ReviewStatus): void {
    this.http.patch<Review>(`/api/v1/reviews/${reviewId}/status`, { status }).subscribe({
      next: (updated) => {
        const normalized = this.normalizeReview(updated);
        this._reviews.update((list) => list.map((r) => (r.id === normalized.id ? normalized : r)));
        this.toast.success('Review updated');
      },
    });
  }

  markReviewHelpful(reviewId: string): void {
    this.http.post<Review>(`/api/v1/reviews/${reviewId}/helpful`, {}).subscribe({
      next: (updated) => {
        const normalized = this.normalizeReview(updated);
        this._reviews.update((list) => list.map((r) => (r.id === normalized.id ? normalized : r)));
      },
    });
  }

  // Admin Catalog Mutations
  saveProduct(product: Product): void {
    const numericId = Number(product.id);
    const isExisting = Number.isInteger(numericId) && numericId > 0 && !String(product.id).startsWith('prod-');
    const payload = {
      slug: product.slug,
      name: product.name,
      brandId: Number(product.brandId),
      categoryId: Number(product.categoryId),
      shortDescription: product.shortDescription,
      description: product.description,
      price: product.price,
      originalPrice: product.originalPrice ?? null,
      discountPercent: product.discountPercent ?? null,
      images: product.images,
      sku: product.sku,
      status: product.status,
      featured: product.featured,
      isBestSeller: product.isBestSeller,
      isNewArrival: product.isNewArrival,
      tags: product.tags,
      specifications: product.specifications,
      careInstructions: product.careInstructions ?? null,
      warranty: product.warranty ?? null,
      deliveryEstimate: product.deliveryEstimate,
      returnWindowDays: product.returnWindowDays,
      taxRatePercent: product.taxRatePercent,
      seoTitle: product.seoTitle ?? null,
      seoDescription: product.seoDescription ?? null,
      variants: product.variants.map((v) => ({
        id: Number(v.id) > 0 && !String(v.id).startsWith('var-') ? Number(v.id) : null,
        sku: v.sku,
        name: v.name,
        colorName: v.colorName ?? null,
        colorHex: v.colorHex ?? null,
        size: v.size ?? null,
        capacity: v.capacity ?? null,
        price: v.price,
        originalPrice: v.originalPrice ?? null,
        imageUrl: v.imageUrl ?? null,
        images: v.images ?? [],
        stock: v.stock,
        lowStockThreshold: v.lowStockThreshold,
        active: v.active,
      })),
    };

    const req$ = isExisting
      ? this.http.put<Product>(`/api/v1/products/${numericId}`, payload)
      : this.http.post<Product>('/api/v1/products', payload);

    req$.subscribe({
      next: (saved) => {
        const normalized = this.normalizeProduct(saved);
        this._products.update((list) =>
          isExisting
            ? list.map((p) => (p.id === normalized.id ? normalized : p))
            : [normalized, ...list]
        );
        this.toast.success('Product saved', normalized.name);
      },
    });
  }

  deleteProduct(productId: string): void {
    this.http.delete(`/api/v1/products/${productId}`).subscribe({
      next: () => {
        this._products.update((list) => list.filter((p) => p.id !== String(productId)));
        this.toast.info('Product deleted');
      },
    });
  }

  adjustVariantStock(
    productId: string,
    variantId: string,
    change: number,
    reason: InventoryAdjustment['reason'],
    notes: string
  ): void {
    this.http
      .post<InventoryAdjustment>(`/api/v1/products/${productId}/variants/${variantId}/stock`, {
        change,
        reason,
        notes,
      })
      .subscribe({
        next: (log) => {
          const normalizedLog: InventoryAdjustment = {
            ...log,
            id: String(log.id),
            productId: String(log.productId),
            variantId: String(log.variantId),
          };
          this._adjustments.update((list) => [normalizedLog, ...list]);
          this._products.update((list) =>
            list.map((p) => {
              if (p.id !== String(productId)) return p;
              const variants = p.variants.map((v) =>
                v.id === String(variantId) ? { ...v, stock: log.newStock } : v
              );
              const stock = variants.reduce((sum, v) => sum + (v.active ? v.stock : 0), 0);
              return { ...p, variants, stock };
            })
          );
          this.toast.success('Stock adjusted', `${log.sku}: ${log.newStock} units`);
        },
      });
  }

  saveCategory(category: Category): void {
    const numericId = Number(category.id);
    const isExisting = Number.isInteger(numericId) && numericId > 0 && !String(category.id).startsWith('cat-');
    const payload = {
      name: category.name,
      slug: category.slug,
      icon: category.icon,
      description: category.description,
      imageUrl: category.imageUrl,
      parentId: category.parentId ? Number(category.parentId) : null,
      featured: category.featured,
    };

    const req$ = isExisting
      ? this.http.put<Category>(`/api/v1/categories/${numericId}`, payload)
      : this.http.post<Category>('/api/v1/categories', payload);

    req$.subscribe({
      next: (saved) => {
        const normalized = this.normalizeCategory(saved);
        this._categories.update((list) =>
          isExisting ? list.map((c) => (c.id === normalized.id ? normalized : c)) : [...list, normalized]
        );
        this.toast.success('Category saved', normalized.name);
      },
    });
  }

  deleteCategory(id: string): void {
    this.http.delete(`/api/v1/categories/${id}`).subscribe({
      next: () => {
        this._categories.update((list) => list.filter((c) => c.id !== String(id)));
        this.toast.info('Category deleted');
      },
    });
  }

  saveBrand(brand: Brand): void {
    const numericId = Number(brand.id);
    const isExisting = Number.isInteger(numericId) && numericId > 0 && !String(brand.id).startsWith('brand-');
    const payload = {
      name: brand.name,
      slug: brand.slug,
      description: brand.description,
      country: brand.country,
      active: brand.active,
    };

    const req$ = isExisting
      ? this.http.put<Brand>(`/api/v1/brands/${numericId}`, payload)
      : this.http.post<Brand>('/api/v1/brands', payload);

    req$.subscribe({
      next: (saved) => {
        const normalized = { ...saved, id: String(saved.id) };
        this._brands.update((list) =>
          isExisting ? list.map((b) => (b.id === normalized.id ? normalized : b)) : [...list, normalized]
        );
        this.toast.success('Brand saved', normalized.name);
      },
    });
  }

  deleteBrand(id: string): void {
    this.http.delete(`/api/v1/brands/${id}`).subscribe({
      next: () => {
        this._brands.update((list) => list.filter((b) => b.id !== String(id)));
        this.toast.info('Brand deleted');
      },
    });
  }

  private normalizeProduct(p: Product): Product {
    return {
      ...p,
      id: String(p.id),
      brandId: String(p.brandId),
      categoryId: String(p.categoryId),
      variants: (p.variants ?? []).map((v) => ({ ...v, id: String(v.id) })),
    };
  }

  private normalizeCategory(c: Category): Category {
    return {
      ...c,
      id: String(c.id),
      parentId: c.parentId !== null && c.parentId !== undefined ? String(c.parentId) : undefined,
    };
  }

  private normalizeReview(r: Review): Review {
    return {
      ...r,
      id: String(r.id),
      productId: String(r.productId),
      customerId: String(r.customerId),
    };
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
      // Ignore storage quota errors
    }
  }
}
