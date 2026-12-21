import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { LucideAngularModule, Search } from 'lucide-angular';
import { CatalogService } from '../../core/services/catalog.service';
import { BrandLoaderComponent } from '../../shared/components/brand-loader/brand-loader.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { ProductCardComponent } from '../../shared/components/product-card/product-card.component';

@Component({
  selector: 'app-search',
  standalone: true,
  imports: [FormsModule, LucideAngularModule, BrandLoaderComponent, ProductCardComponent, EmptyStateComponent],
  templateUrl: './search.component.html',
})
export class SearchComponent {
  readonly catalog = inject(CatalogService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  queryInput = '';
  readonly activeQuery = signal('');
  readonly isLoading = signal(true);
  readonly Search = Search;

  readonly results = computed(() =>
    this.catalog.filterProducts({ query: this.activeQuery() })
  );

  constructor() {
    this.route.queryParamMap.subscribe((params) => {
      const q = params.get('q') ?? '';
      this.queryInput = q;
      this.activeQuery.set(q);
      this.isLoading.set(true);
      setTimeout(() => this.isLoading.set(false), 300);
    });
  }

  submit(): void {
    const q = this.queryInput.trim();
    if (q) {
      this.catalog.recordSearch(q);
    }
    this.router.navigate(['/search'], { queryParams: q ? { q } : {} });
  }

  applyTerm(term: string): void {
    this.queryInput = term;
    this.submit();
  }
}
