import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CsvImportExportService } from '../../../../core/services/csv-import-export.service';
import { OrderService } from '../../../../core/services/order.service';
import { DataImportExportComponent } from '../../../../shared/components/data-import-export/data-import-export.component';
import { PaginationComponent } from '../../../../shared/components/pagination/pagination.component';
import { SelectDropdownComponent, SelectOption } from '../../../../shared/components/select-dropdown/select-dropdown.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-orders',
  standalone: true,
  imports: [RouterLink, FormsModule, DatePipe, DataImportExportComponent, StatusBadgeComponent, PaginationComponent, SelectDropdownComponent, InrCurrencyPipe],
  templateUrl: './admin-orders.component.html',
})
export class AdminOrdersComponent implements OnInit {
  private readonly orderService = inject(OrderService);
  private readonly csv = inject(CsvImportExportService);

  ngOnInit(): void {
    this.orderService.loadOrders(true);
  }

  search = signal('');
  statusFilter = signal('');
  readonly page = signal(1);
  readonly pageSize = 10;

  readonly statusOptions: SelectOption[] = [
    { value: '', label: 'All Statuses' },
    { value: 'placed', label: 'Placed' },
    { value: 'confirmed', label: 'Confirmed' },
    { value: 'processing', label: 'Processing' },
    { value: 'shipped', label: 'Shipped' },
    { value: 'delivered', label: 'Delivered' },
    { value: 'cancelled', label: 'Cancelled' },
  ];

  readonly filtered = computed(() => {
    const q = this.search().trim().toLowerCase();
    const st = this.statusFilter();
    return this.orderService.orders().filter((o) => {
      if (st && o.status !== st) return false;
      if (q && !o.orderNumber.toLowerCase().includes(q) && !o.customerName.toLowerCase().includes(q)) return false;
      return true;
    });
  });

  readonly paginated = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.filtered().slice(start, start + this.pageSize);
  });

  exportCsv(): void {
    this.csv.exportExcel(
      'mora-orders.xlsx',
      ['OrderNumber', 'CustomerName', 'CustomerEmail', 'CreatedAt', 'PaymentStatus', 'Status', 'TotalINR'],
      this.filtered().map((o) => [
        o.orderNumber,
        o.customerName,
        o.customerEmail,
        o.createdAt,
        o.paymentStatus,
        o.status,
        o.total,
      ])
    );
  }
}
