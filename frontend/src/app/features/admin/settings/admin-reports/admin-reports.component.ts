import { Component, OnInit, inject, signal } from '@angular/core';
import { LucideAngularModule, Download, FileSpreadsheet, FileText, X } from 'lucide-angular';
import { CatalogService } from '../../../../core/services/catalog.service';
import { OrderService } from '../../../../core/services/order.service';
import { ToastService } from '../../../../core/services/toast.service';

type ReportKind = 'orders' | 'inventory';
type ExportFormat = 'csv' | 'excel';

@Component({
  selector: 'app-admin-reports',
  standalone: true,
  imports: [LucideAngularModule],
  templateUrl: './admin-reports.component.html',
})
export class AdminReportsComponent implements OnInit {
  private readonly orderService = inject(OrderService);
  private readonly catalog = inject(CatalogService);
  private readonly toast = inject(ToastService);

  ngOnInit(): void {
    this.catalog.ensureProductsLoaded(true);
    this.orderService.loadOrders(true);
  }

  readonly pendingReport = signal<ReportKind | null>(null);

  readonly Download = Download;
  readonly FileSpreadsheet = FileSpreadsheet;
  readonly FileText = FileText;
  readonly X = X;

  exportReport(kind: ReportKind, format: ExportFormat): void {
    const headers =
      kind === 'orders'
        ? ['OrderNumber', 'Customer', 'Status', 'PaymentStatus', 'TotalINR', 'CreatedAt']
        : ['SKU', 'Product', 'Variant', 'Stock', 'LowStockThreshold', 'PriceINR'];

    const rows: string[][] =
      kind === 'orders'
        ? this.orderService.orders().map((o) => [
            o.orderNumber,
            o.customerName,
            o.status,
            o.paymentStatus,
            String(o.total),
            o.createdAt,
          ])
        : this.catalog.products().flatMap((p) =>
            p.variants.map((v) => [
              v.sku,
              p.name,
              v.name,
              String(v.stock),
              String(v.lowStockThreshold),
              String(v.price),
            ])
          );

    if (format === 'csv') {
      const csv = [headers, ...rows]
        .map((r) => r.map((c) => `"${String(c).replace(/"/g, '""')}"`).join(','))
        .join('\n');
      this.downloadBlob(`mora-${kind}-report.csv`, csv, 'text/csv;charset=utf-8;');
    } else {
      const htmlTable = `
        <html xmlns:o="urn:schemas-microsoft-com:office:office" xmlns:x="urn:schemas-microsoft-com:office:excel">
        <head><meta charset="UTF-8"></head>
        <body>
          <table border="1">
            <thead><tr>${headers.map((h) => `<th>${h}</th>`).join('')}</tr></thead>
            <tbody>${rows.map((r) => `<tr>${r.map((c) => `<td>${c}</td>`).join('')}</tr>`).join('')}</tbody>
          </table>
        </body>
        </html>`;
      this.downloadBlob(`mora-${kind}-report.xls`, htmlTable, 'application/vnd.ms-excel;charset=utf-8;');
    }
    this.pendingReport.set(null);
  }

  private downloadBlob(filename: string, content: string, mime: string): void {
    const blob = new Blob([content], { type: mime });
    const url = URL.createObjectURL(blob);
    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    link.click();
    URL.revokeObjectURL(url);
    this.toast.success('Report exported', filename);
  }
}
