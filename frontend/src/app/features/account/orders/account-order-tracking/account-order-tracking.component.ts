import { DatePipe } from '@angular/common';
import { Component, computed, inject, input, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import {
  LucideAngularModule,
  ArrowLeft,
  CheckCircle2,
  Clock,
  Copy,
  Check,
  MapPin,
  Package,
  PackageCheck,
  RotateCcw,
  ShoppingBag,
  Truck,
  XCircle,
} from 'lucide-angular';
import { OrderStatus } from '../../../../core/models/order.model';
import { OrderService } from '../../../../core/services/order.service';
import { ToastService } from '../../../../core/services/toast.service';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

interface TrackingStage {
  key: string;
  label: string;
  icon: any;
}

@Component({
  selector: 'app-account-order-tracking',
  standalone: true,
  imports: [
    RouterLink,
    DatePipe,
    LucideAngularModule,
    EmptyStateComponent,
    StatusBadgeComponent,
    InrCurrencyPipe,
  ],
  styleUrl: './account-order-tracking.component.css',
  templateUrl: './account-order-tracking.component.html',
})
export class AccountOrderTrackingComponent {
  private readonly orderService = inject(OrderService);
  private readonly toast = inject(ToastService);

  readonly orderNumber = input.required<string>();
  readonly order = computed(() => this.orderService.getOrderByNumber(this.orderNumber()));
  readonly copied = signal(false);

  readonly ArrowLeft = ArrowLeft;
  readonly CheckCircle2 = CheckCircle2;
  readonly Clock = Clock;
  readonly Copy = Copy;
  readonly Check = Check;
  readonly MapPin = MapPin;
  readonly Package = Package;
  readonly PackageCheck = PackageCheck;
  readonly RotateCcw = RotateCcw;
  readonly ShoppingBag = ShoppingBag;
  readonly Truck = Truck;
  readonly XCircle = XCircle;

  readonly stages: TrackingStage[] = [
    { key: 'Placed', label: 'Ordered', icon: ShoppingBag },
    { key: 'Confirmed', label: 'Confirmed', icon: CheckCircle2 },
    { key: 'Processing', label: 'Packed', icon: Package },
    { key: 'Shipped', label: 'Shipped', icon: Truck },
    { key: 'Delivered', label: 'Delivered', icon: PackageCheck },
  ];

  readonly isExceptionStatus = computed(() => {
    const s = this.order()?.status;
    return s === 'Cancelled' || s === 'Returned' || s === 'Refunded';
  });

  readonly currentStageIndex = computed(() => {
    const s = this.order()?.status;
    switch (s) {
      case 'Placed':
        return 0;
      case 'Confirmed':
        return 1;
      case 'Processing':
        return 2;
      case 'Shipped':
      case 'OutForDelivery':
        return 3;
      case 'Delivered':
        return 4;
      default:
        return 0;
    }
  });

  readonly progressPercent = computed(() => {
    const idx = this.currentStageIndex();
    return (idx / (this.stages.length - 1)) * 100;
  });

  readonly reversedTimeline = computed(() => {
    const o = this.order();
    if (!o) return [];
    const tl = o.timeline ?? [];
    if (tl.length > 0) {
      return [...tl].reverse();
    }
    return [
      {
        status: o.status,
        title: `Order ${o.status.replace(/_/g, ' ')}`,
        description: o.deliveryEstimate || 'Order recorded and awaiting next update.',
        location: o.shippingAddress?.city ? `${o.shippingAddress.city}, ${o.shippingAddress.state}` : undefined,
        timestamp: o.createdAt,
      },
    ];
  });

  getStatusIcon(status: OrderStatus): any {
    switch (status) {
      case 'Placed':
        return ShoppingBag;
      case 'Confirmed':
        return CheckCircle2;
      case 'Processing':
        return Package;
      case 'Shipped':
        return Truck;
      case 'OutForDelivery':
        return MapPin;
      case 'Delivered':
        return PackageCheck;
      case 'Cancelled':
        return XCircle;
      case 'Returned':
      case 'Refunded':
        return RotateCcw;
      default:
        return CheckCircle2;
    }
  }

  copyAwb(awb: string): void {
    navigator.clipboard?.writeText(awb);
    this.copied.set(true);
    this.toast.success('Tracking number copied', awb);
    setTimeout(() => this.copied.set(false), 2000);
  }
}
