import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CatalogService } from '../../../../core/services/catalog.service';
import { CsvImportExportService } from '../../../../core/services/csv-import-export.service';
import { ToastService } from '../../../../core/services/toast.service';
import { DataImportExportComponent } from '../../../../shared/components/data-import-export/data-import-export.component';
import { PaginationComponent } from '../../../../shared/components/pagination/pagination.component';
import { ToggleSwitchComponent } from '../../../../shared/components/toggle-switch/toggle-switch.component';

@Component({
  selector: 'app-admin-inventory',
  standalone: true,
  imports: [FormsModule, RouterLink, DataImportExportComponent, PaginationComponent, ToggleSwitchComponent],
  templateUrl: './admin-inventory.component.html',
})
export class AdminInventoryComponent {
  private readonly catalog = inject(CatalogService);
  private readonly csv = inject(CsvImportExportService);
  private readonly toast = inject(ToastService);

  constructor() {
    this.catalog.ensureProductsLoaded(true);
  }

  search = signal('');
  lowStockOnly = signal(false);
  readonly page = signal(1);
  readonly pageSize = 12;

  readonly items = computed(() =>
    this.catalog.products().flatMap((p) =>
      p.variants.map((v) => ({
        productId: p.id,
        productName: p.name,
        variantId: v.id,
        variantName: v.name,
        sku: v.sku,
        stock: v.stock,
        threshold: v.lowStockThreshold,
      }))
    )
  );

  readonly filtered = computed(() => {
    const q = this.search().trim().toLowerCase();
    return this.items().filter((i) => {
      if (this.lowStockOnly() && i.stock > i.threshold) return false;
      if (q && !i.sku.toLowerCase().includes(q) && !i.productName.toLowerCase().includes(q)) return false;
      return true;
    });
  });

  readonly paginated = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.filtered().slice(start, start + this.pageSize);
  });

  adjust(productId: string, variantId: string, delta: number): void {
    this.catalog.adjustVariantStock(
      productId,
      variantId,
      delta,
      delta > 0 ? 'restock' : 'audit',
      `Quick adjustment (${delta > 0 ? '+' : ''}${delta})`
    );
    this.toast.success('Stock updated');
  }

  exportCsv(): void {
    this.csv.exportExcel(
      'mora-inventory.xlsx',
      ['SKU', 'ProductName', 'VariantName', 'AvailableStock', 'LowStockThreshold'],
      this.filtered().map((i) => [i.sku, i.productName, i.variantName, i.stock, i.threshold])
    );
  }
}
