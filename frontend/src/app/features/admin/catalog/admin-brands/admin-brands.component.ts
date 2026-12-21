import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CatalogService } from '../../../../core/services/catalog.service';
import { ToastService } from '../../../../core/services/toast.service';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-admin-brands',
  standalone: true,
  imports: [FormsModule, StatusBadgeComponent],
  templateUrl: './admin-brands.component.html',
})
export class AdminBrandsComponent {
  readonly catalog = inject(CatalogService);
  private readonly toast = inject(ToastService);
  readonly showForm = signal(false);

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
}
