import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AdminConfigService } from '../../../../core/services/admin-config.service';
import { CsvImportExportService } from '../../../../core/services/csv-import-export.service';
import { DataImportExportComponent } from '../../../../shared/components/data-import-export/data-import-export.component';
import { PaginationComponent } from '../../../../shared/components/pagination/pagination.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-customers',
  standalone: true,
  imports: [
    FormsModule,
    DatePipe,
    DataImportExportComponent,
    PaginationComponent,
    StatusBadgeComponent,
    InrCurrencyPipe,
  ],
  templateUrl: './admin-customers.component.html',
})
export class AdminCustomersComponent {
  readonly adminConfig = inject(AdminConfigService);
  private readonly csv = inject(CsvImportExportService);
  search = signal('');
  readonly page = signal(1);
  readonly pageSize = 10;

  readonly templateHeaders = ['FullName', 'Email', 'Phone', 'Status'];
  readonly templateSample = ['Aarav Sharma', 'aarav.sharma@example.com', '+91 9876543210', 'active'];

  readonly filtered = computed(() => {
    const q = this.search().trim().toLowerCase();
    return this.adminConfig.customers().filter((c) =>
      !q || c.fullName.toLowerCase().includes(q) || c.email.toLowerCase().includes(q)
    );
  });

  readonly paginated = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.filtered().slice(start, start + this.pageSize);
  });

  exportCsv(): void {
    this.csv.exportExcel(
      'mora-customers.xlsx',
      ['FullName', 'Email', 'Phone', 'Status', 'TotalOrders', 'TotalSpent', 'JoinedAt'],
      this.filtered().map((c) => [
        c.fullName,
        c.email,
        c.phone,
        c.status,
        c.totalOrders,
        c.totalSpent,
        c.joinedAt,
      ])
    );
  }

  importCsv(rows: Record<string, string>[]): void {
    const items = rows
      .map((r) => ({
        fullName: r['FullName'] || r['fullName'] || r['name'] || '',
        email: r['Email'] || r['email'] || '',
        phone: r['Phone'] || r['phone'] || '',
        status: r['Status'] || r['status'] || 'active',
      }))
      .filter((x) => x.fullName && x.email);

    if (items.length > 0) {
      this.adminConfig.importCustomers(items);
    }
  }
}
