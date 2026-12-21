import { DatePipe } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { AuthService } from '../../../../core/services/auth.service';
import { OrderService } from '../../../../core/services/order.service';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-account-returns',
  standalone: true,
  imports: [DatePipe, EmptyStateComponent, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './account-returns.component.html',
})
export class AccountReturnsComponent {
  private readonly auth = inject(AuthService);
  private readonly orderService = inject(OrderService);

  readonly returns = computed(() => {
    const uid = this.auth.currentUser()?.id ?? 'cust-1';
    return this.orderService.returns().filter((r) => r.customerId === uid);
  });
}
