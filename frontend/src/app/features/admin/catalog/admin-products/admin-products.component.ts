import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, Plus, Search, Pencil, Trash2 } from 'lucide-angular';
import { Product } from '../../../../core/models/catalog.model';
import { CatalogService } from '../../../../core/services/catalog.service';
import { ToastService } from '../../../../core/services/toast.service';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { PaginationComponent } from '../../../../shared/components/pagination/pagination.component';
import { SelectDropdownComponent, SelectOption } from '../../../../shared/components/select-dropdown/select-dropdown.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-products',
  standalone: true,
  imports: [
    RouterLink,
    FormsModule,
    LucideAngularModule,
    StatusBadgeComponent,
    PaginationComponent,
    SelectDropdownComponent,
    ConfirmDialogComponent,
    InrCurrencyPipe,
  ],
  templateUrl: './admin-products.component.html',
})
export class AdminProductsComponent {
  readonly catalog = inject(CatalogService);
  private readonly toast = inject(ToastService);

  search = signal('');
  categoryFilter = signal('');
  statusFilter = signal('');
  readonly page = signal(1);
  readonly pageSize = 8;
  readonly productToDelete = signal<Product | null>(null);

  readonly Plus = Plus;
  readonly Search = Search;
  readonly Pencil = Pencil;
  readonly Trash2 = Trash2;

  readonly categoryOptions = computed<SelectOption[]>(() => [
    { value: '', label: 'All Departments' },
    ...this.catalog.categories().map((c) => ({ value: c.slug, label: c.name })),
  ]);

  readonly statusOptions: SelectOption[] = [
    { value: '', label: 'All Statuses' },
    { value: 'active', label: 'Active' },
    { value: 'draft', label: 'Draft' },
    { value: 'archived', label: 'Archived' },
  ];

  readonly filtered = computed(() => {
    const q = this.search().trim().toLowerCase();
    const cat = this.categoryFilter();
    const status = this.statusFilter();
    return this.catalog.products().filter((p) => {
      if (q && !p.name.toLowerCase().includes(q) && !p.sku.toLowerCase().includes(q)) return false;
      if (cat && p.categorySlug !== cat) return false;
      if (status && p.status !== status) return false;
      return true;
    });
  });

  readonly paginated = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.filtered().slice(start, start + this.pageSize);
  });

  confirmDelete(): void {
    const p = this.productToDelete();
    if (p) {
      this.catalog.deleteProduct(p.id);
      this.toast.info('Product deleted', p.name);
      this.productToDelete.set(null);
    }
  }
}
