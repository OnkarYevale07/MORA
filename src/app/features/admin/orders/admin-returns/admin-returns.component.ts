import { DatePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ReturnStatus } from '../../../../core/models/order.model';
import { OrderService } from '../../../../core/services/order.service';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-returns',
  standalone: true,
  imports: [FormsModule, DatePipe, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './admin-returns.component.html',
})
export class AdminReturnsComponent {
  readonly orderService = inject(OrderService);

  update(id: string, status: ReturnStatus): void {
    this.orderService.updateReturnStatus(id, status);
  }
}
