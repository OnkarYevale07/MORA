import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CatalogService } from '../../../../core/services/catalog.service';
import { PaginationComponent } from '../../../../shared/components/pagination/pagination.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-variants',
  standalone: true,
  imports: [RouterLink, PaginationComponent, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './admin-variants.component.html',
})
export class AdminVariantsComponent {
  private readonly catalog = inject(CatalogService);

  readonly page = signal(1);
  readonly pageSize = 12;

  constructor() {
    this.catalog.ensureProductsLoaded(true);
  }

  readonly rows = computed(() =>
    this.catalog.products().flatMap((p) =>
      p.variants.map((v) => ({
        productId: p.id,
        productName: p.name,
        sku: v.sku,
        variantName: v.name,
        price: v.price,
        stock: v.stock,
      }))
    )
  );

  readonly paginated = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.rows().slice(start, start + this.pageSize);
  });
}
