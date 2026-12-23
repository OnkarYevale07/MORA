import { Component, OnInit, computed, inject } from '@angular/core';
import { LucideAngularModule, TrendingUp, BarChart3, Percent, ShoppingCart, Award } from 'lucide-angular';
import { CatalogService } from '../../../../core/services/catalog.service';
import { OrderService } from '../../../../core/services/order.service';
import { StarRatingComponent } from '../../../../shared/components/star-rating/star-rating.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-analytics',
  standalone: true,
  imports: [LucideAngularModule, StarRatingComponent, InrCurrencyPipe],
  templateUrl: './admin-analytics.component.html',
})
export class AdminAnalyticsComponent implements OnInit {
  private readonly catalog = inject(CatalogService);
  readonly orderService = inject(OrderService);

  ngOnInit(): void {
    this.catalog.ensureProductsLoaded(true);
    this.orderService.loadOrders(true);
  }

  readonly TrendingUp = TrendingUp;
  readonly BarChart3 = BarChart3;
  readonly Percent = Percent;
  readonly ShoppingCart = ShoppingCart;
  readonly Award = Award;

  readonly topProducts = computed(() =>
    [...this.catalog.products()].sort((a, b) => b.reviewCount - a.reviewCount).slice(0, 6)
  );

  readonly categoryBreakdown = [
    { name: 'Electronics', revenue: 184500, share: 42 },
    { name: 'Fashion', revenue: 118900, share: 27 },
    { name: 'Bags & Luggage', revenue: 72400, share: 16 },
    { name: 'Home & Kitchen', revenue: 41200, share: 9 },
    { name: 'Beauty & Care', revenue: 26800, share: 6 },
  ];

  readonly funnelSteps = [
    { label: 'Product Views', count: '14,820', rate: '100%' },
    { label: 'Add to Bag', count: '1,920', rate: '13.0%' },
    { label: 'Checkout Started', count: '740', rate: '5.0%' },
    { label: 'Orders Completed', count: '496', rate: '3.35%' },
  ];
}
