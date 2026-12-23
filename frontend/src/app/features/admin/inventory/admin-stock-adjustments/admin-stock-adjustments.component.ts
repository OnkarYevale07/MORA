import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { InventoryAdjustment } from '../../../../core/models/admin.model';
import { CatalogService } from '../../../../core/services/catalog.service';
import { ToastService } from '../../../../core/services/toast.service';
import { PaginationComponent } from '../../../../shared/components/pagination/pagination.component';

@Component({
  selector: 'app-admin-stock-adjustments',
  standalone: true,
  imports: [FormsModule, DatePipe, PaginationComponent],
  templateUrl: './admin-stock-adjustments.component.html',
})
export class AdminStockAdjustmentsComponent {
  readonly catalog = inject(CatalogService);
  private readonly toast = inject(ToastService);

  constructor() {
    this.catalog.ensureProductsLoaded(true);
    this.catalog.ensureAdjustmentsLoaded();
  }

  readonly skuOptions = computed(() =>
    this.catalog.products().flatMap((p) =>
      p.variants.map((v) => ({
        key: `${p.id}::${v.id}`,
        label: `${v.sku} — ${p.name} (${v.name})`,
        stock: v.stock,
      }))
    )
  );

  selectedSkuKey = this.skuOptions()[0]?.key ?? '';
  changeQty = 10;
  reason: InventoryAdjustment['reason'] = 'restock';
  notes = '';
  readonly page = signal(1);
  readonly pageSize = 10;

  readonly paginatedAdjustments = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.catalog.adjustments().slice(start, start + this.pageSize);
  });

  submitAdjustment(): void {
    const [productId, variantId] = this.selectedSkuKey.split('::');
    if (!productId || !variantId || this.changeQty === 0) return;
    this.catalog.adjustVariantStock(productId, variantId, Number(this.changeQty), this.reason, this.notes || 'Manual adjustment');
    this.toast.success('Inventory adjustment recorded');
    this.notes = '';
  }
}
