import { DatePipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, computed, effect, inject, input, signal, untracked } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import {
  LucideAngularModule,
  Heart,
  Minus,
  Plus,
  ShoppingBag,
  Truck,
  RotateCcw,
  ShieldCheck,
  CheckCircle2,
  ZoomIn,
  Zap,
  MapPin,
  FileText,
  SlidersHorizontal,
  Star,
  Share2,
  Tag,
  ThumbsUp,
  Copy,
  Sparkles,
  Maximize2,
  ChevronLeft,
  ChevronRight,
  X,
  Award,
  BadgeCheck,
  HelpCircle,
} from 'lucide-angular';
import { Product, ProductVariant } from '../../core/models/catalog.model';
import { AiReviewSummaryResponse, AiService } from '../../core/services/ai.service';
import { AuthService } from '../../core/services/auth.service';
import { CartService } from '../../core/services/cart.service';
import { CatalogService } from '../../core/services/catalog.service';
import { ToastService } from '../../core/services/toast.service';
import { WishlistService } from '../../core/services/wishlist.service';
import { BrandLoaderComponent } from '../../shared/components/brand-loader/brand-loader.component';
import { BreadcrumbsComponent, BreadcrumbItem } from '../../shared/components/breadcrumbs/breadcrumbs.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { ProductCardComponent } from '../../shared/components/product-card/product-card.component';
import { StarRatingComponent } from '../../shared/components/star-rating/star-rating.component';
import { InrCurrencyPipe } from '../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-product-details',
  standalone: true,
  imports: [
    FormsModule,
    DatePipe,
    LucideAngularModule,
    BrandLoaderComponent,
    BreadcrumbsComponent,
    EmptyStateComponent,
    ProductCardComponent,
    StarRatingComponent,
    InrCurrencyPipe,
  ],
  templateUrl: './product-details.component.html',
})
export class ProductDetailsComponent {
  readonly catalog = inject(CatalogService);
  readonly cart = inject(CartService);
  readonly wishlist = inject(WishlistService);
  private readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);
  private readonly http = inject(HttpClient);
  private readonly ai = inject(AiService);

  readonly id = input.required<string>();

  readonly selectedImageIdx = signal(0);
  readonly zoomed = signal(false);
  readonly lightboxOpen = signal(false);
  readonly hoverZoomActive = signal(false);
  readonly zoomOriginX = signal(50);
  readonly zoomOriginY = signal(50);
  readonly selectedVariant = signal<ProductVariant | undefined>(undefined);
  readonly quantity = signal(1);
  readonly activeTab = signal<'overview' | 'specs' | 'care' | 'qa'>('overview');
  readonly showReviewForm = signal(false);
  readonly hoverRating = signal(0);
  readonly pinDeliveryMsg = signal<string | null>(null);
  readonly reviewStarFilter = signal<number | null>(null);
  readonly helpfulVotedIds = signal<Set<string>>(new Set());

  pinCheckInput = '560038';
  newReviewRating = 5;
  newReviewTitle = '';
  newReviewComment = '';

  readonly Heart = Heart;
  readonly Minus = Minus;
  readonly Plus = Plus;
  readonly ShoppingBag = ShoppingBag;
  readonly Truck = Truck;
  readonly RotateCcw = RotateCcw;
  readonly ShieldCheck = ShieldCheck;
  readonly CheckCircle2 = CheckCircle2;
  readonly ZoomIn = ZoomIn;
  readonly Zap = Zap;
  readonly MapPin = MapPin;
  readonly FileText = FileText;
  readonly SlidersHorizontal = SlidersHorizontal;
  readonly Star = Star;
  readonly Share2 = Share2;
  readonly Tag = Tag;
  readonly ThumbsUp = ThumbsUp;
  readonly Copy = Copy;
  readonly Sparkles = Sparkles;
  readonly Maximize2 = Maximize2;
  readonly ChevronLeft = ChevronLeft;
  readonly ChevronRight = ChevronRight;
  readonly X = X;
  readonly Award = Award;
  readonly BadgeCheck = BadgeCheck;
  readonly HelpCircle = HelpCircle;

  readonly product = signal<Product | undefined>(undefined);
  readonly relatedProducts = signal<Product[]>([]);
  readonly reviewSummary = signal<AiReviewSummaryResponse | null>(null);
  readonly isLoading = signal(true);

  readonly galleryImages = computed(() => {
    const p = this.product();
    if (!p) return [];
    const variant = this.selectedVariant();
    if (variant?.images && variant.images.length > 0) {
      return variant.images;
    }
    const set = new Set<string>();
    if (variant?.imageUrl) set.add(variant.imageUrl);
    for (const img of p.images) set.add(img);
    return Array.from(set);
  });

  readonly activeImage = computed(() => {
    const imgs = this.galleryImages();
    if (!imgs.length) return '';
    return imgs[this.selectedImageIdx()] ?? imgs[0] ?? '';
  });

  readonly isWishlisted = computed(() => {
    const p = this.product();
    return p ? this.wishlist.isWishlisted(p.id) : false;
  });

  readonly reviews = computed(() => {
    const p = this.product();
    return p ? this.catalog.getReviewsForProduct(p.id) : [];
  });

  readonly ratingBreakdown = computed(() => {
    const list = this.reviews();
    const total = list.length;
    return [5, 4, 3, 2, 1].map((stars) => {
      const count = list.filter((r) => Math.round(r.rating) === stars).length;
      const percent = total > 0 ? Math.round((count / total) * 100) : 0;
      return { stars, count, percent };
    });
  });

  readonly filteredReviews = computed(() => {
    const star = this.reviewStarFilter();
    const list = this.reviews();
    return star === null ? list : list.filter((r) => Math.round(r.rating) === star);
  });

  readonly recentlyViewed = computed(() => {
    const currentId = this.product()?.id;
    return this.catalog
      .recentlyViewedProducts()
      .filter((item) => item.id !== currentId)
      .slice(0, 4);
  });

  readonly savingsAmount = computed(() => {
    const p = this.product();
    if (!p) return 0;
    const price = this.selectedVariant()?.price ?? p.price;
    const orig = this.selectedVariant()?.originalPrice ?? p.originalPrice ?? 0;
    return orig > price ? orig - price : 0;
  });

  readonly breadcrumbs = computed<BreadcrumbItem[]>(() => {
    const p = this.product();
    if (!p) return [{ label: 'Home', route: '/' }, { label: 'Products', route: '/products' }];
    return [
      { label: 'Home', route: '/' },
      { label: p.categoryName, route: ['/category', p.categorySlug] },
      { label: p.name },
    ];
  });

  constructor() {
    effect((onCleanup) => {
      const idOrSlug = this.id();
      if (!idOrSlug) {
        this.product.set(undefined);
        this.relatedProducts.set([]);
        this.isLoading.set(false);
        return;
      }

      untracked(() => {
        this.isLoading.set(true);
        this.product.set(undefined);
        this.relatedProducts.set([]);
        this.reviewSummary.set(null);
      });

      let relatedSub: { unsubscribe(): void } | undefined;
      let summarySub: { unsubscribe(): void } | undefined;
      const productSub = this.catalog.fetchProductByIdOrSlug(idOrSlug).subscribe({
        next: (p) => {
          this.product.set(p);
          this.isLoading.set(false);
          this.selectedImageIdx.set(0);
          this.zoomed.set(false);
          this.quantity.set(1);
          const firstAvailable = p.variants.find((v) => v.active && v.stock > 0) ?? p.variants[0];
          this.selectedVariant.set(firstAvailable);
          this.catalog.recordProductView(p.id);

          relatedSub = this.ai.getRecommendations(p.id, 4).subscribe({
            next: (res) => {
              this.relatedProducts.set(res.items);
            },
          });

          summarySub = this.ai.getReviewSummary(p.id).subscribe({
            next: (res) => {
              this.reviewSummary.set(res.hasReviews ? res : null);
            },
          });
        },
        error: () => {
          this.product.set(undefined);
          this.relatedProducts.set([]);
          this.reviewSummary.set(null);
          this.isLoading.set(false);
        },
      });

      onCleanup(() => {
        productSub.unsubscribe();
        relatedSub?.unsubscribe();
        summarySub?.unsubscribe();
      });
    });
  }

  onImageMouseMove(event: MouseEvent): void {
    const target = event.currentTarget as HTMLElement;
    const rect = target.getBoundingClientRect();
    if (!rect.width || !rect.height) return;
    const x = Math.min(100, Math.max(0, ((event.clientX - rect.left) / rect.width) * 100));
    const y = Math.min(100, Math.max(0, ((event.clientY - rect.top) / rect.height) * 100));
    this.zoomOriginX.set(Number(x.toFixed(1)));
    this.zoomOriginY.set(Number(y.toFixed(1)));
    this.hoverZoomActive.set(true);
  }

  onImageMouseLeave(): void {
    this.hoverZoomActive.set(false);
  }

  selectVariant(variant: ProductVariant): void {
    this.selectedVariant.set(variant);
    this.quantity.set(1);
    this.selectedImageIdx.set(0);
    this.zoomed.set(false);
  }

  prevLightboxImage(): void {
    const len = this.galleryImages().length;
    if (len <= 1) return;
    this.selectedImageIdx.update((i) => (i - 1 + len) % len);
  }

  nextLightboxImage(): void {
    const len = this.galleryImages().length;
    if (len <= 1) return;
    this.selectedImageIdx.update((i) => (i + 1) % len);
  }

  incrementQty(): void {
    const max = this.selectedVariant()?.stock ?? 1;
    this.quantity.update((q) => Math.min(q + 1, max));
  }

  decrementQty(): void {
    this.quantity.update((q) => Math.max(1, q - 1));
  }

  addToBag(event?: Event): void {
    (event?.currentTarget as HTMLElement | null)?.blur();
    const p = this.product();
    const v = this.selectedVariant();
    if (p && v) {
      this.cart.addToCart(p, v, this.quantity(), false);
    }
  }

  buyNow(): void {
    const p = this.product();
    const v = this.selectedVariant();
    if (p && v && this.cart.addToCart(p, v, this.quantity(), false)) {
      this.router.navigate(['/checkout']);
    }
  }

  checkPinDelivery(): void {
    const clean = this.pinCheckInput.trim();
    if (!/^\d{6}$/.test(clean)) {
      this.toast.error('Invalid PIN code', 'Please enter a 6-digit PIN code.');
      return;
    }
    const est = this.product()?.deliveryEstimate ?? '2–4 business days';
    this.http
      .get<{ pin: string; city: string; state?: string }>(`/api/v1/shipping-zones/pincode/${clean}`)
      .subscribe({
        next: (res) => {
          const location = res.state ? `${res.city}, ${res.state}` : res.city;
          this.pinDeliveryMsg.set(
            `Delivery to ${location} (${clean}) — Estimated ${est}. Cash on Delivery available.`
          );
        },
        error: () => {
          this.pinDeliveryMsg.set(
            `Delivery available to ${clean} — Estimated ${est}. Cash on Delivery available.`
          );
        },
      });
  }

  shareProduct(): void {
    const p = this.product();
    if (!p) return;
    const url = typeof window !== 'undefined' ? window.location.href : '';
    if (typeof navigator !== 'undefined' && navigator.share) {
      navigator.share({ title: p.name, text: p.shortDescription, url }).catch(() => {});
      return;
    }
    if (typeof navigator !== 'undefined' && navigator.clipboard && url) {
      navigator.clipboard.writeText(url).then(() => {
        this.toast.success('Link copied', 'Product link copied to clipboard.');
      });
    }
  }

  copyCoupon(code: string): void {
    if (typeof navigator !== 'undefined' && navigator.clipboard) {
      navigator.clipboard.writeText(code).then(() => {
        this.toast.success('Coupon copied', `Use code ${code} at checkout.`);
      });
    }
  }

  markHelpful(reviewId: string): void {
    const voted = this.helpfulVotedIds();
    if (voted.has(reviewId)) return;
    this.helpfulVotedIds.set(new Set([...voted, reviewId]));
    this.catalog.markReviewHelpful(reviewId);
    this.toast.success('Thanks for your feedback');
  }

  submitReview(): void {
    const p = this.product();
    if (!p || !this.newReviewTitle.trim() || !this.newReviewComment.trim()) return;
    const user = this.auth.currentUser();
    this.catalog.addReview({
      productId: p.id,
      productName: p.name,
      customerId: user?.id ?? 'guest',
      customerName: user?.fullName ?? 'Guest Shopper',
      rating: this.newReviewRating,
      title: this.newReviewTitle.trim(),
      comment: this.newReviewComment.trim(),
      verifiedPurchase: Boolean(user),
    });
    this.newReviewTitle = '';
    this.newReviewComment = '';
    this.showReviewForm.set(false);
    this.toast.success('Thank you!', 'Your review has been published.');
  }
}
