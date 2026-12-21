import { Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, Package, ArrowRight } from 'lucide-angular';
import { OrderService } from '../../../core/services/order.service';
import { EmptyStateComponent } from '../../../shared/components/empty-state/empty-state.component';
import { InrCurrencyPipe } from '../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-order-confirmation',
  standalone: true,
  imports: [RouterLink, LucideAngularModule, EmptyStateComponent, InrCurrencyPipe],
  templateUrl: './order-confirmation.component.html',
  styleUrl: './order-confirmation.component.css',
})
export class OrderConfirmationComponent {
  private readonly orderService = inject(OrderService);
  readonly orderNumber = input.required<string>();
  readonly order = computed(() => this.orderService.getOrderByNumber(this.orderNumber()));

  readonly Package = Package;
  readonly ArrowRight = ArrowRight;
}
