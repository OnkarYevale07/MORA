import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';
import { OrderService } from '../../../../core/services/order.service';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-account-orders',
  standalone: true,
  imports: [RouterLink, DatePipe, EmptyStateComponent, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './account-orders.component.html',
})
export class AccountOrdersComponent implements OnInit {
  private readonly auth = inject(AuthService);
  private readonly orderService = inject(OrderService);

  ngOnInit(): void {
    this.orderService.loadOrders();
  }

  readonly orders = computed(() => {
    const uid = this.auth.currentUser()?.id ?? 'cust-1';
    return this.orderService.getCustomerOrders(uid);
  });
}
