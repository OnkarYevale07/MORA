import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  LucideAngularModule,
  ArrowRight,
  ChevronLeft,
  ChevronRight,
  Truck,
  RotateCcw,
  ShieldCheck,
  Headphones,
  Flame,
  TrendingUp,
  Sparkles,
  Award,
} from 'lucide-angular';
import { AdminConfigService } from '../../core/services/admin-config.service';
import { CatalogService } from '../../core/services/catalog.service';
import { CategoryIconComponent } from '../../shared/components/category-icon/category-icon.component';
import { ProductCardComponent } from '../../shared/components/product-card/product-card.component';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [RouterLink, LucideAngularModule, ProductCardComponent, CategoryIconComponent],
  templateUrl: './home.component.html',
})
export class HomeComponent {
  readonly catalog = inject(CatalogService);
  private readonly adminConfig = inject(AdminConfigService);

  constructor() {
    this.catalog.ensureCatalogLoaded(false);
  }

  readonly slideIdx = signal(0);

  readonly slides = computed(() => [
    {
      eyebrow: this.adminConfig.homepageContent().heroEyebrow,
      title: this.adminConfig.homepageContent().heroTitle,
      subtitle: this.adminConfig.homepageContent().heroSubtitle,
      ctaLabel: this.adminConfig.homepageContent().heroCtaLabel,
      ctaLink: this.adminConfig.homepageContent().heroCtaLink,
      imageUrl: this.adminConfig.homepageContent().heroImageUrl,
    },
    {
      eyebrow: 'Electronics & Audio',
      title: 'Noise-cancelling headphones, mechanical keyboards & more.',
      subtitle: 'Authorized brand warranty with fast express delivery to your PIN code.',
      ctaLabel: 'Shop Electronics',
      ctaLink: '/category/electronics',
      imageUrl: 'https://images.unsplash.com/photo-1505740420928-5e560c06d30e?auto=format&fit=crop&w=1400&q=80',
    },
    {
      eyebrow: 'Fashion & Footwear',
      title: 'Organic cotton essentials, overshirts & everyday sneakers.',
      subtitle: 'Breathable fabrics and modern silhouettes with 14-day easy size exchanges.',
      ctaLabel: 'Shop Fashion',
      ctaLink: '/category/fashion',
      imageUrl: 'https://images.unsplash.com/photo-1441986300917-64674bd600d8?auto=format&fit=crop&w=1400&q=80',
    },
  ]);

  readonly activeSlide = computed(() => this.slides()[this.slideIdx()] ?? this.slides()[0]);

  readonly dealProducts = computed(() =>
    this.catalog
      .activeProducts()
      .filter((p) => (p.discountPercent ?? 0) >= 15)
      .slice(0, 4)
  );

  readonly ArrowRight = ArrowRight;
  readonly ChevronLeft = ChevronLeft;
  readonly ChevronRight = ChevronRight;
  readonly Truck = Truck;
  readonly RotateCcw = RotateCcw;
  readonly ShieldCheck = ShieldCheck;
  readonly Headphones = Headphones;
  readonly Flame = Flame;
  readonly TrendingUp = TrendingUp;
  readonly Sparkles = Sparkles;
  readonly Award = Award;

  prevSlide(): void {
    const len = this.slides().length;
    this.slideIdx.update((i) => (i - 1 + len) % len);
  }

  nextSlide(): void {
    const len = this.slides().length;
    this.slideIdx.update((i) => (i + 1) % len);
  }
}
