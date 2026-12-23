import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, Plus, Search, Pencil, Trash2 } from 'lucide-angular';
import { Product, ProductStatus } from '../../../../core/models/catalog.model';
import { CatalogService } from '../../../../core/services/catalog.service';
import { CsvImportExportService } from '../../../../core/services/csv-import-export.service';
import { ToastService } from '../../../../core/services/toast.service';
import { ConfirmDialogComponent } from '../../../../shared/components/confirm-dialog/confirm-dialog.component';
import { DataImportExportComponent } from '../../../../shared/components/data-import-export/data-import-export.component';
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
    ConfirmDialogComponent,
    DataImportExportComponent,
    PaginationComponent,
    SelectDropdownComponent,
    StatusBadgeComponent,
    InrCurrencyPipe,
  ],
  templateUrl: './admin-products.component.html',
})
export class AdminProductsComponent {
  readonly catalog = inject(CatalogService);
  private readonly csv = inject(CsvImportExportService);
  private readonly toast = inject(ToastService);

  readonly templateHeaders = [
    'Name',
    'Slug',
    'SKU',
    'BrandName',
    'CategorySlug',
    'Price',
    'OriginalPrice',
    'Stock',
    'Status',
    'ShortDescription',
    'Description',
    'ImageUrl',
  ];
  readonly templateSample = [
    'Wireless Studio Mouse',
    'wireless-studio-mouse',
    'MORA-MSE-101',
    'Keychron',
    'electronics',
    '2499',
    '2999',
    '25',
    'active',
    'Ergonomic wireless mouse with silent clicks.',
    'Full-featured wireless mouse for all-day productivity.',
    'https://images.unsplash.com/photo-1527864550417-7fd91fc51a46?auto=format&fit=crop&w=900&q=80',
  ];

  constructor() {
    this.catalog.ensureProductsLoaded(true);
    this.catalog.ensureCategoriesLoaded();
    this.catalog.ensureBrandsLoaded();
  }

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

  exportCsv(): void {
    this.csv.exportExcel(
      'mora-products.xlsx',
      this.templateHeaders,
      this.filtered().map((p) => [
        p.name,
        p.slug,
        p.sku,
        p.brandName,
        p.categorySlug,
        p.price,
        p.originalPrice ?? '',
        p.stock,
        p.status,
        p.shortDescription,
        p.description,
        p.images[0] ?? '',
      ])
    );
  }

  importCsv(rows: Record<string, string>[]): void {
    const brands = this.catalog.brands();
    const categories = this.catalog.categories();
    let count = 0;

    for (const r of rows) {
      const name = (r['Name'] || r['name'] || '').trim();
      const sku = (r['SKU'] || r['sku'] || '').trim();
      if (!name || !sku) continue;

      const brandQuery = (r['BrandName'] || r['BrandId'] || '').trim().toLowerCase();
      const catQuery = (r['CategorySlug'] || r['CategoryName'] || r['CategoryId'] || '').trim().toLowerCase();
      const brand =
        brands.find((b) => b.name.toLowerCase() === brandQuery || b.id === brandQuery) ?? brands[0];
      const category =
        categories.find(
          (c) => c.slug.toLowerCase() === catQuery || c.name.toLowerCase() === catQuery || c.id === catQuery
        ) ?? categories[0];

      if (!brand || !category) continue;

      const price = Math.max(1, Number(r['Price'] || r['price'] || 999));
      const orig = Number(r['OriginalPrice'] || r['originalPrice'] || 0);
      const stock = Math.max(0, Number(r['Stock'] || r['stock'] || 10));
      const statusRaw = (r['Status'] || 'active').toLowerCase();
      const status: ProductStatus =
        statusRaw === 'draft' || statusRaw === 'archived' ? statusRaw : 'active';
      const imageUrl =
        (r['ImageUrl'] || r['imageUrl'] || '').trim() ||
        'https://images.unsplash.com/photo-1593062096033-9a26b09da705?auto=format&fit=crop&w=1000&q=80';
      const slug = (r['Slug'] || r['slug'] || name.toLowerCase().replace(/[^a-z0-9]+/g, '-')).trim();

      this.catalog.saveProduct({
        id: `prod-${Date.now()}-${count}`,
        slug,
        name,
        brandId: brand.id,
        brandName: brand.name,
        categoryId: category.id,
        categoryName: category.name,
        categorySlug: category.slug,
        shortDescription: (r['ShortDescription'] || name).trim(),
        description: (r['Description'] || r['ShortDescription'] || name).trim(),
        price,
        originalPrice: orig > price ? orig : undefined,
        discountPercent: orig > price ? Math.round(((orig - price) / orig) * 100) : undefined,
        rating: 4.5,
        reviewCount: 0,
        images: [imageUrl],
        variants: [
          {
            id: `var-${Date.now()}-${count}`,
            sku: `${sku}-STD`,
            name: 'Standard',
            price,
            originalPrice: orig > price ? orig : undefined,
            imageUrl,
            images: [imageUrl],
            stock,
            lowStockThreshold: 5,
            active: true,
          },
        ],
        sku,
        stock,
        status,
        featured: false,
        isBestSeller: false,
        isNewArrival: true,
        tags: [],
        specifications: [],
        deliveryEstimate: '2–4 business days',
        returnWindowDays: 14,
        taxRatePercent: 18,
        createdAt: new Date().toISOString(),
      });
      count++;
    }

    if (count > 0) {
      this.toast.success('Products import started', `Importing ${count} product(s).`);
    } else {
      this.toast.error('No valid product rows', 'Ensure Name, SKU, and valid Brand/Category exist.');
    }
  }
}
