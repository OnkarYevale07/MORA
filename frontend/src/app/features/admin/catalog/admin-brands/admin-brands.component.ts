import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CatalogService } from '../../../../core/services/catalog.service';
import { CsvImportExportService } from '../../../../core/services/csv-import-export.service';
import { ToastService } from '../../../../core/services/toast.service';
import { DataImportExportComponent } from '../../../../shared/components/data-import-export/data-import-export.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-admin-brands',
  standalone: true,
  imports: [FormsModule, DataImportExportComponent, StatusBadgeComponent],
  templateUrl: './admin-brands.component.html',
})
export class AdminBrandsComponent {
  readonly catalog = inject(CatalogService);
  private readonly csv = inject(CsvImportExportService);
  private readonly toast = inject(ToastService);
  readonly showForm = signal(false);

  readonly templateHeaders = ['Name', 'Slug', 'Country', 'Description', 'Active'];
  readonly templateSample = ['Sony', 'sony', 'Japan', 'Consumer electronics and audio.', 'true'];

  constructor() {
    this.catalog.ensureBrandsLoaded();
  }

  name = '';
  country = 'India';

  create(): void {
    if (!this.name.trim()) return;
    this.catalog.saveBrand({
      id: `brand-${Date.now()}`,
      name: this.name.trim(),
      slug: this.name.trim().toLowerCase().replace(/\s+/g, '-'),
      description: 'Partner brand.',
      country: this.country,
      active: true,
    });
    this.toast.success('Brand added', this.name);
    this.name = '';
    this.showForm.set(false);
  }

  exportCsv(): void {
    this.csv.exportExcel(
      'mora-brands.xlsx',
      this.templateHeaders,
      this.catalog.brands().map((b) => [b.name, b.slug, b.country, b.description, b.active])
    );
  }

  importCsv(rows: Record<string, string>[]): void {
    let count = 0;
    for (const r of rows) {
      const name = (r['Name'] || r['name'] || '').trim();
      if (!name) continue;
      const slug = (r['Slug'] || r['slug'] || name.toLowerCase().replace(/\s+/g, '-')).trim();
      this.catalog.saveBrand({
        id: `brand-${Date.now()}-${count}`,
        name,
        slug,
        country: (r['Country'] || r['country'] || 'India').trim(),
        description: (r['Description'] || r['description'] || 'Partner brand.').trim(),
        active: (r['Active'] || r['active'] || 'true').toLowerCase() !== 'false',
      });
      count++;
    }
    if (count > 0) {
      this.toast.success('Brands import started', `Importing ${count} brand(s).`);
    }
  }
}
