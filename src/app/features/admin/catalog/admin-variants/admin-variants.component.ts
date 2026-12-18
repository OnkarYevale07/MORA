import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CatalogService } from '../../../../core/services/catalog.service';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-variants',
  standalone: true,
  imports: [RouterLink, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './admin-variants.component.html',
})
export class AdminVariantsComponent {
  private readonly catalog = inject(CatalogService);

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
}
