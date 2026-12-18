import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { CatalogService } from '../../../../core/services/catalog.service';
import { ToastService } from '../../../../core/services/toast.service';
import { ToggleSwitchComponent } from '../../../../shared/components/toggle-switch/toggle-switch.component';

@Component({
  selector: 'app-admin-inventory',
  standalone: true,
  imports: [FormsModule, RouterLink, ToggleSwitchComponent],
  templateUrl: './admin-inventory.component.html',
})
export class AdminInventoryComponent {
  private readonly catalog = inject(CatalogService);
  private readonly toast = inject(ToastService);

  search = signal('');
  lowStockOnly = signal(false);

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
}
