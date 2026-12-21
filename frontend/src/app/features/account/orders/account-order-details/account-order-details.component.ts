import { DatePipe } from '@angular/common';
import { Component, computed, inject, input } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { OrderService } from '../../../../core/services/order.service';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-account-order-details',
  standalone: true,
  imports: [RouterLink, DatePipe, EmptyStateComponent, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './account-order-details.component.html',
})
export class AccountOrderDetailsComponent {
  private readonly orderService = inject(OrderService);
  private readonly router = inject(Router);
  readonly orderNumber = input.required<string>();
  readonly order = computed(() => this.orderService.getOrderByNumber(this.orderNumber()));

  requestReturn(
    orderNumber: string,
    itemName: string,
    sku: string,
    refundAmount: number,
    customerId: string,
    customerName: string
  ): void {
    this.orderService.createReturnRequest({
      orderNumber,
      customerId,
      customerName,
      itemName,
      sku,
      quantity: 1,
      reason: 'Customer requested return via order details',
      refundAmount,
    });
    this.router.navigate(['/account/returns']);
  }
}
