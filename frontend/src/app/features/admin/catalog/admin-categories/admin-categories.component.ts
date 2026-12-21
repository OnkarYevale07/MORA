import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Category } from '../../../../core/models/catalog.model';
import { CatalogService } from '../../../../core/services/catalog.service';
import { ToastService } from '../../../../core/services/toast.service';

@Component({
  selector: 'app-admin-categories',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './admin-categories.component.html',
})
export class AdminCategoriesComponent {
  readonly catalog = inject(CatalogService);
  private readonly toast = inject(ToastService);
  readonly showForm = signal(false);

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
}
