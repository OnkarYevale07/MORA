import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ReturnStatus } from '../../../../core/models/order.model';
import { CsvImportExportService } from '../../../../core/services/csv-import-export.service';
import { OrderService } from '../../../../core/services/order.service';
import { DataImportExportComponent } from '../../../../shared/components/data-import-export/data-import-export.component';
import { PaginationComponent } from '../../../../shared/components/pagination/pagination.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-returns',
  standalone: true,
  imports: [FormsModule, DatePipe, DataImportExportComponent, PaginationComponent, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './admin-returns.component.html',
})
export class AdminReturnsComponent implements OnInit {
  readonly orderService = inject(OrderService);
  private readonly csv = inject(CsvImportExportService);
  readonly page = signal(1);
  readonly pageSize = 10;

  readonly paginated = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.orderService.returns().slice(start, start + this.pageSize);
  });

  ngOnInit(): void {
    this.orderService.loadReturns(true);
  }

  update(id: string, status: ReturnStatus): void {
    this.orderService.updateReturnStatus(id, status);
  }

  exportCsv(): void {
    this.csv.exportExcel(
      'mora-returns.xlsx',
      ['ReturnNumber', 'OrderNumber', 'CustomerName', 'ItemName', 'Reason', 'RefundAmountINR', 'Status', 'CreatedAt'],
      this.orderService.returns().map((r) => [
        r.returnNumber,
        r.orderNumber,
        r.customerName,
        r.itemName,
        r.reason,
        r.refundAmount,
        r.status,
        r.createdAt,
      ])
    );
  }
}
