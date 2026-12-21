import { DatePipe } from '@angular/common';
import { Component, computed, inject, input } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { OrderStatus } from '../../../../core/models/order.model';
import { OrderService } from '../../../../core/services/order.service';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-order-details',
  standalone: true,
  imports: [RouterLink, FormsModule, DatePipe, EmptyStateComponent, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './admin-order-details.component.html',
})
export class AdminOrderDetailsComponent {
  private readonly orderService = inject(OrderService);
  readonly orderNumber = input.required<string>();
  readonly order = computed(() => this.orderService.getOrderByNumber(this.orderNumber()));

  updateStatus(orderNumber: string, status: OrderStatus): void {
    this.orderService.updateOrderStatus(orderNumber, status);
  }
}
