import { Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import {
  LucideAngularModule,
  SlidersHorizontal,
  X,
  ArrowUpDown,
  ChevronDown,
  Sparkles,
  Clock,
  TrendingUp,
  TrendingDown,
  Star,
  LayoutGrid,
  List,
  FolderTree,
  Award,
  IndianRupee,
  PackageCheck,
  Check,
  ShoppingBag,
} from 'lucide-angular';
import { ProductSortOption } from '../../../core/models/catalog.model';
import { CartService } from '../../../core/services/cart.service';
import { CatalogService } from '../../../core/services/catalog.service';
import { BreadcrumbsComponent, BreadcrumbItem } from '../../../shared/components/breadcrumbs/breadcrumbs.component';
import { BrandLoaderComponent } from '../../../shared/components/brand-loader/brand-loader.component';
import { CategoryIconComponent } from '../../../shared/components/category-icon/category-icon.component';
import { EmptyStateComponent } from '../../../shared/components/empty-state/empty-state.component';
import { PaginationComponent } from '../../../shared/components/pagination/pagination.component';
import { ProductCardComponent } from '../../../shared/components/product-card/product-card.component';
import { InrCurrencyPipe } from '../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [
    FormsModule,
    RouterLink,
    LucideAngularModule,
    BreadcrumbsComponent,
    BrandLoaderComponent,
    CategoryIconComponent,
    ProductCardComponent,
    EmptyStateComponent,
    PaginationComponent,
    InrCurrencyPipe,
  ],
  templateUrl: './product-list.component.html',
})
export class ProductListComponent {
  readonly catalog = inject(CatalogService);
  private readonly cart = inject(CartService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly slug = input<string | undefined>(undefined);

  readonly mobileFiltersOpen = signal(false);
  readonly sortMenuOpen = signal(false);
  readonly isLoading = signal(true);
  readonly viewMode = signal<'grid' | 'list'>('grid');
  readonly selectedBrands = signal<string[]>([]);
  readonly maxPrice = signal<number | undefined>(undefined);
  readonly minRating = signal<number | undefined>(undefined);
  readonly inStockOnly = signal(false);
  readonly sort = signal<ProductSortOption>('relevance');
  readonly page = signal(1);
  readonly pageSize = 9;
  readonly priceCaps = [2000, 5000, 15000, 30000];

  readonly SlidersHorizontal = SlidersHorizontal;
  readonly X = X;
  readonly ArrowUpDown = ArrowUpDown;
  readonly ChevronDown = ChevronDown;
  readonly LayoutGrid = LayoutGrid;
  readonly List = List;
  readonly FolderTree = FolderTree;
  readonly Award = Award;
  readonly IndianRupee = IndianRupee;
  readonly Star = Star;
  readonly PackageCheck = PackageCheck;
  readonly Check = Check;
  readonly ShoppingBag = ShoppingBag;

  readonly sortOptions: { value: ProductSortOption; label: string; icon: any }[] = [
    { value: 'relevance', label: 'Relevance', icon: Sparkles },
    { value: 'newest', label: 'Newest Arrivals', icon: Clock },
    { value: 'price_asc', label: 'Price: Low to High', icon: TrendingUp },
    { value: 'price_desc', label: 'Price: High to Low', icon: TrendingDown },
    { value: 'rating', label: 'Customer Rating', icon: Star },
  ];

  readonly activeSortOption = computed(
    () => this.sortOptions.find((o) => o.value === this.sort()) ?? this.sortOptions[0]
  );

  readonly activeCategorySlug = computed(() => this.slug());
  readonly activeCategory = computed(() => {
    const s = this.slug();
    return s ? this.catalog.getCategoryBySlug(s) : undefined;
  });

  readonly pageTitle = computed(() => this.activeCategory()?.name ?? 'All Products');
  readonly pageDescription = computed(
    () =>
      this.activeCategory()?.description ??
      'Explore electronics, fashion, home & kitchen, beauty, bags, fitness, books, and accessories.'
  );

  readonly breadcrumbs = computed<BreadcrumbItem[]>(() => {
    const crumbs: BreadcrumbItem[] = [
      { label: 'Home', route: '/' },
      { label: 'Products', route: '/products' },
    ];
    if (this.activeCategory()) {
      crumbs.push({ label: this.activeCategory()!.name });
    }
    return crumbs;
  });

  readonly filteredProducts = computed(() =>
    this.catalog.filterProducts({
      categorySlug: this.activeCategorySlug(),
      brandIds: this.selectedBrands(),
      maxPrice: this.maxPrice(),
      minRating: this.minRating(),
      inStockOnly: this.inStockOnly(),
      sort: this.sort(),
    })
  );

  readonly paginatedProducts = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.filteredProducts().slice(start, start + this.pageSize);
  });

  readonly hasActiveFilters = computed(
    () =>
      this.selectedBrands().length > 0 ||
      this.maxPrice() !== undefined ||
      this.minRating() !== undefined ||
      this.inStockOnly()
  );

  constructor() {
    this.route.queryParamMap.pipe(takeUntilDestroyed()).subscribe((params) => {
      const sortParam = params.get('sort') as ProductSortOption | null;
      if (sortParam) this.sort.set(sortParam);
      const brands = params.get('brands');
      this.selectedBrands.set(brands ? brands.split(',').filter(Boolean) : []);
      const maxP = params.get('maxPrice');
      this.maxPrice.set(maxP ? Number(maxP) : undefined);
      const minR = params.get('minRating');
      this.minRating.set(minR ? Number(minR) : undefined);
      this.inStockOnly.set(params.get('inStock') === 'true');
      const p = params.get('page');
      this.page.set(p ? Math.max(1, Number(p)) : 1);
    });

    effect(() => {
      this.slug();
      untracked(() => {
        this.page.set(1);
        this.triggerListLoad();
      });
    });
  }

  private triggerListLoad(): void {
    this.isLoading.set(true);
    setTimeout(() => this.isLoading.set(false), 320);
  }

  getBrandName(id: string): string {
    return this.catalog.brands().find((b) => b.id === id)?.name ?? id;
  }

  quickAdd(productId: string): void {
    const product = this.catalog.getProductByIdOrSlug(productId);
    const variant = product?.variants.find((v) => v.active && v.stock > 0);
    if (product && variant) {
      this.cart.addToCart(product, variant, 1, true);
    }
  }

  toggleBrand(brandId: string): void {
    const current = this.selectedBrands();
    const next = current.includes(brandId)
      ? current.filter((b) => b !== brandId)
      : [...current, brandId];
    this.selectedBrands.set(next);
    this.page.set(1);
    this.syncQueryParams();
  }

  setMaxPrice(cap: number | undefined): void {
    this.maxPrice.set(cap);
    this.page.set(1);
    this.syncQueryParams();
  }

  setMinRating(rating: number | undefined): void {
    this.minRating.set(rating);
    this.page.set(1);
    this.syncQueryParams();
  }

  toggleInStock(): void {
    this.inStockOnly.update((v) => !v);
    this.page.set(1);
    this.syncQueryParams();
  }

  onSortChange(value: ProductSortOption): void {
    this.sort.set(value);
    this.page.set(1);
    this.syncQueryParams();
  }

  onPageChange(p: number): void {
    this.page.set(p);
    this.syncQueryParams();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  clearAllFilters(): void {
    this.selectedBrands.set([]);
    this.maxPrice.set(undefined);
    this.minRating.set(undefined);
    this.inStockOnly.set(false);
    this.sort.set('relevance');
    this.page.set(1);
    this.syncQueryParams();
  }

  private syncQueryParams(): void {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: {
        sort: this.sort() !== 'relevance' ? this.sort() : null,
        brands: this.selectedBrands().length ? this.selectedBrands().join(',') : null,
        maxPrice: this.maxPrice() ?? null,
        minRating: this.minRating() ?? null,
        inStock: this.inStockOnly() ? 'true' : null,
        page: this.page() > 1 ? this.page() : null,
      },
      queryParamsHandling: 'merge',
    });
  }
}
