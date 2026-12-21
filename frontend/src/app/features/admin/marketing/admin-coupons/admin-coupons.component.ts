import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AdminConfigService } from '../../../../core/services/admin-config.service';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-coupons',
  standalone: true,
  imports: [FormsModule, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './admin-coupons.component.html',
})
export class AdminCouponsComponent {
  readonly adminConfig = inject(AdminConfigService);
  readonly showForm = signal(false);

  code = '';
  discountType: 'percentage' | 'fixed' = 'percentage';
  value = 15;

  create(): void {
    if (!this.code.trim()) return;
    this.adminConfig.saveCoupon({
      id: `cpn-${Date.now()}`,
      code: this.code.trim().toUpperCase(),
      description: `${this.value}${this.discountType === 'percentage' ? '%' : '₹'} off`,
      discountType: this.discountType,
      value: Number(this.value),
      minOrderAmount: 1500,
      validFrom: '2026-01-01',
      validUntil: '2027-12-31',
      usageLimit: 250,
      usedCount: 0,
      active: true,
    });
    this.code = '';
    this.showForm.set(false);
  }
}
