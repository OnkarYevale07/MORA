import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  LucideAngularModule,
  IndianRupee,
  ShoppingBag,
  Package,
  AlertTriangle,
  TrendingUp,
  Calendar,
  ArrowUpRight,
} from 'lucide-angular';
import { CatalogService } from '../../../../core/services/catalog.service';
import { OrderService } from '../../../../core/services/order.service';
import { SelectDropdownComponent, SelectOption } from '../../../../shared/components/select-dropdown/select-dropdown.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [
    RouterLink,
    DatePipe,
    LucideAngularModule,
    StatusBadgeComponent,
    SelectDropdownComponent,
    InrCurrencyPipe,
  ],
  templateUrl: './admin-dashboard.component.html',
})
export class AdminDashboardComponent implements OnInit {
  readonly catalog = inject(CatalogService);
  readonly orderService = inject(OrderService);

  ngOnInit(): void {
    this.catalog.ensureProductsLoaded(true);
    this.orderService.loadOrders(true);
    this.orderService.loadReturns(true);
  }

  readonly range = signal<'7d' | '30d' | '90d'>('30d');

  readonly IndianRupee = IndianRupee;
  readonly ShoppingBag = ShoppingBag;
  readonly Package = Package;
  readonly AlertTriangle = AlertTriangle;
  readonly TrendingUp = TrendingUp;
  readonly Calendar = Calendar;
  readonly ArrowUpRight = ArrowUpRight;

  readonly rangeOptions: SelectOption[] = [
    { value: '7d', label: 'Last 7 days' },
    { value: '30d', label: 'Last 30 days' },
    { value: '90d', label: 'Last 90 days' },
  ];

  setRange(val: string): void {
    this.range.set((val as '7d' | '30d' | '90d') || '30d');
  }

  readonly totalRevenue = computed(() =>
    this.orderService.orders().reduce((sum, o) => sum + o.total, 0)
  );

  readonly avgOrderValue = computed(() => {
    const list = this.orderService.orders();
    return list.length ? Math.round(this.totalRevenue() / list.length) : 0;
  });

  readonly lowStockVariants = computed(() => {
    const alerts: { productName: string; variantName: string; sku: string; stock: number }[] = [];
    for (const p of this.catalog.products()) {
      for (const v of p.variants) {
        if (v.stock <= v.lowStockThreshold) {
          alerts.push({ productName: p.name, variantName: v.name, sku: v.sku, stock: v.stock });
        }
      }
    }
    return alerts;
  });

  readonly chartData = computed(() => {
    if (this.range() === '7d') {
      return [
        { label: 'Mon', value: 14500 },
        { label: 'Tue', value: 22400 },
        { label: 'Wed', value: 18900 },
        { label: 'Thu', value: 31200 },
        { label: 'Fri', value: 27800 },
        { label: 'Sat', value: 38400 },
        { label: 'Sun', value: 29500 },
      ];
    }
    if (this.range() === '90d') {
      return [
        { label: 'Oct', value: 245000 },
        { label: 'Nov', value: 318000 },
        { label: 'Dec', value: 436500 },
      ];
    }
    return [
      { label: 'W1', value: 84000 },
      { label: 'W2', value: 112000 },
      { label: 'W3', value: 98500 },
      { label: 'W4', value: 142000 },
    ];
  });

  readonly maxChartValue = computed(() =>
    Math.max(...this.chartData().map((d) => d.value), 1)
  );
}
