import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../core/services/auth.service';
import { OrderService } from '../../../core/services/order.service';
import { WishlistService } from '../../../core/services/wishlist.service';
import { StatusBadgeComponent } from '../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-account-dashboard',
  standalone: true,
  imports: [RouterLink, DatePipe, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './account-dashboard.component.html',
})
export class AccountDashboardComponent implements OnInit {
  readonly auth = inject(AuthService);
  readonly wishlist = inject(WishlistService);
  private readonly orderService = inject(OrderService);

  ngOnInit(): void {
    this.orderService.loadOrders();
  }

  readonly orders = computed(() => {
    const uid = this.auth.currentUser()?.id ?? 'cust-1';
    return this.orderService.getCustomerOrders(uid);
  });
}
