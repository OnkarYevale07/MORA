import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { LucideAngularModule, RotateCcw, X } from 'lucide-angular';
import { OrderItem } from '../../../../core/models/order.model';
import { OrderService } from '../../../../core/services/order.service';
import { EmptyStateComponent } from '../../../../shared/components/empty-state/empty-state.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-account-order-details',
  standalone: true,
  imports: [RouterLink, DatePipe, FormsModule, LucideAngularModule, EmptyStateComponent, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './account-order-details.component.html',
})
export class AccountOrderDetailsComponent implements OnInit {
  private readonly orderService = inject(OrderService);
  private readonly router = inject(Router);

  ngOnInit(): void {
    this.orderService.loadReturns();
  }

  readonly orderNumber = input.required<string>();
  readonly order = computed(() => this.orderService.getOrderByNumber(this.orderNumber()));
  readonly existingReturn = computed(() => this.orderService.getReturnForOrder(this.orderNumber()));

  readonly RotateCcw = RotateCcw;
  readonly X = X;

  readonly returnModalOpen = signal(false);
  readonly submittingReturn = signal(false);
  selectedSku = '';
  selectedReason = '';
  customReason = '';
  additionalNotes = '';

  readonly returnReasons = [
    'Damaged or defective product',
    'Wrong item or variant delivered',
    'Size / fit issue',
    'Product quality not as expected',
    'Missing parts or accessories',
    'Changed my mind / no longer needed',
    'Other',
  ];

  openReturnModal(items: OrderItem[]): void {
    if (this.existingReturn()) return;
    this.selectedSku = items[0]?.sku ?? '';
    this.selectedReason = '';
    this.customReason = '';
    this.additionalNotes = '';
    this.returnModalOpen.set(true);
  }

  closeReturnModal(): void {
    this.returnModalOpen.set(false);
  }

  isReturnFormValid(): boolean {
    if (!this.selectedSku || !this.selectedReason) return false;
    if (this.selectedReason === 'Other' && !this.customReason.trim()) return false;
    return true;
  }

  submitReturn(): void {
    const o = this.order();
    if (!o || !this.isReturnFormValid() || this.submittingReturn() || this.existingReturn()) return;

    const item = o.items.find((i) => i.sku === this.selectedSku) ?? o.items[0];
    if (!item) return;

    const finalReason =
      this.selectedReason === 'Other'
        ? `Other: ${this.customReason.trim()}`
        : this.selectedReason;

    this.submittingReturn.set(true);
    this.orderService
      .createReturnRequest({
        orderNumber: o.orderNumber,
        customerId: o.customerId,
        customerName: o.customerName,
        itemName: item.name,
        sku: item.sku,
        quantity: item.quantity,
        reason: finalReason,
        notes: this.additionalNotes.trim() || undefined,
        refundAmount: item.lineTotal,
      })
      .subscribe({
        next: () => {
          this.submittingReturn.set(false);
          this.returnModalOpen.set(false);
          this.router.navigate(['/account/returns']);
        },
        error: () => {
          this.submittingReturn.set(false);
        },
      });
  }
}
