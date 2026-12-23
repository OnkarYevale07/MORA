import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Category } from '../../../../core/models/catalog.model';
import { CatalogService } from '../../../../core/services/catalog.service';
import { CsvImportExportService } from '../../../../core/services/csv-import-export.service';
import { ToastService } from '../../../../core/services/toast.service';
import { DataImportExportComponent } from '../../../../shared/components/data-import-export/data-import-export.component';

@Component({
  selector: 'app-admin-categories',
  standalone: true,
  imports: [FormsModule, DataImportExportComponent],
  templateUrl: './admin-categories.component.html',
})
export class AdminCategoriesComponent {
  readonly catalog = inject(CatalogService);
  private readonly csv = inject(CsvImportExportService);
  private readonly toast = inject(ToastService);
  readonly showForm = signal(false);

  readonly templateHeaders = ['Name', 'Slug', 'Icon', 'Description', 'ImageUrl', 'Featured'];
  readonly templateSample = [
    'Desk Tools',
    'desk-tools',
    'tag',
    'Curated workspace essentials.',
    'https://images.unsplash.com/photo-1593062096033-9a26b09da705?auto=format&fit=crop&w=900&q=80',
    'true',
  ];

  constructor() {
    this.catalog.ensureCategoriesLoaded();
  }

  name = '';
  slug = '';

  create(): void {
    if (!this.name.trim() || !this.slug.trim()) return;
    this.catalog.saveCategory({
      id: `cat-${Date.now()}`,
      name: this.name.trim(),
      slug: this.slug.trim().toLowerCase(),
      icon: 'tag',
      description: 'Curated essentials.',
      imageUrl: 'https://images.unsplash.com/photo-1593062096033-9a26b09da705?auto=format&fit=crop&w=900&q=80',
      productCount: 0,
      featured: true,
    });
    this.toast.success('Category saved', this.name);
    this.name = '';
    this.slug = '';
    this.showForm.set(false);
  }

  remove(cat: Category): void {
    this.catalog.deleteCategory(cat.id);
    this.toast.info('Category removed', cat.name);
  }

  exportCsv(): void {
    this.csv.exportExcel(
      'mora-categories.xlsx',
      this.templateHeaders,
      this.catalog.categories().map((c) => [
        c.name,
        c.slug,
        c.icon,
        c.description,
        c.imageUrl,
        c.featured,
      ])
    );
  }

  importCsv(rows: Record<string, string>[]): void {
    let count = 0;
    for (const r of rows) {
      const name = (r['Name'] || r['name'] || '').trim();
      if (!name) continue;
      const slug = (r['Slug'] || r['slug'] || name.toLowerCase().replace(/\s+/g, '-')).trim();
      this.catalog.saveCategory({
        id: `cat-${Date.now()}-${count}`,
        name,
        slug,
        icon: (r['Icon'] || r['icon'] || 'tag').trim(),
        description: (r['Description'] || r['description'] || 'Curated essentials.').trim(),
        imageUrl:
          (r['ImageUrl'] || r['imageUrl'] || '').trim() ||
          'https://images.unsplash.com/photo-1593062096033-9a26b09da705?auto=format&fit=crop&w=900&q=80',
        productCount: 0,
        featured: (r['Featured'] || r['featured'] || 'true').toLowerCase() !== 'false',
      });
      count++;
    }
    if (count > 0) {
      this.toast.success('Categories import started', `Importing ${count} category/department(s).`);
    }
  }
}
