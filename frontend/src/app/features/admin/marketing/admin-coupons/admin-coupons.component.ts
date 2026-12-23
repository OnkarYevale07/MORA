import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AdminConfigService } from '../../../../core/services/admin-config.service';
import { CsvImportExportService } from '../../../../core/services/csv-import-export.service';
import { ToastService } from '../../../../core/services/toast.service';
import { DataImportExportComponent } from '../../../../shared/components/data-import-export/data-import-export.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-coupons',
  standalone: true,
  imports: [FormsModule, DataImportExportComponent, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './admin-coupons.component.html',
})
export class AdminCouponsComponent {
  readonly adminConfig = inject(AdminConfigService);
  private readonly csv = inject(CsvImportExportService);
  private readonly toast = inject(ToastService);
  readonly showForm = signal(false);

  readonly templateHeaders = ['Code', 'DiscountType', 'Value', 'MinOrderAmount', 'UsageLimit', 'Active'];
  readonly templateSample = ['SAVE15', 'percentage', '15', '1500', '250', 'true'];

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

  exportCsv(): void {
    this.csv.exportExcel(
      'mora-coupons.xlsx',
      this.templateHeaders,
      this.adminConfig.coupons().map((c) => [
        c.code,
        c.discountType,
        c.value,
        c.minOrderAmount,
        c.usageLimit,
        c.active,
      ])
    );
  }

  importCsv(rows: Record<string, string>[]): void {
    let count = 0;
    for (const r of rows) {
      const code = (r['Code'] || r['code'] || '').trim().toUpperCase();
      if (!code) continue;
      const discountType = (r['DiscountType'] || 'percentage').toLowerCase() === 'fixed' ? 'fixed' : 'percentage';
      const value = Math.max(1, Number(r['Value'] || 10));
      const minOrderAmount = Math.max(0, Number(r['MinOrderAmount'] || 0));
      const usageLimit = Math.max(1, Number(r['UsageLimit'] || 250));
      const active = (r['Active'] || 'true').toLowerCase() !== 'false';

      this.adminConfig.saveCoupon({
        id: `cpn-${Date.now()}-${count}`,
        code,
        description: `${value}${discountType === 'percentage' ? '%' : '₹'} off`,
        discountType,
        value,
        minOrderAmount,
        validFrom: '2026-01-01',
        validUntil: '2027-12-31',
        usageLimit,
        usedCount: 0,
        active,
      });
      count++;
    }
    if (count > 0) {
      this.toast.success('Coupons import started', `Importing ${count} coupon(s).`);
    }
  }
}
