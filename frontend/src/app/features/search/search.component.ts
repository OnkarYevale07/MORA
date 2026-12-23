import { Component, effect, inject, signal, untracked } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { LucideAngularModule, Search, Sparkles } from 'lucide-angular';
import { Product } from '../../core/models/catalog.model';
import { AiService, AiSmartSearchIntent } from '../../core/services/ai.service';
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
  private readonly ai = inject(AiService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  queryInput = '';
  readonly activeQuery = signal('');
  readonly isLoading = signal(false);
  readonly results = signal<Product[]>([]);
  readonly intent = signal<AiSmartSearchIntent | null>(null);
  readonly Search = Search;
  readonly Sparkles = Sparkles;

  constructor() {
    this.route.queryParamMap.pipe(takeUntilDestroyed()).subscribe((params) => {
      const q = params.get('q') ?? '';
      this.queryInput = q;
      this.activeQuery.set(q);
    });

    effect((onCleanup) => {
      const q = this.activeQuery().trim();
      if (!q) {
        this.results.set([]);
        this.intent.set(null);
        this.isLoading.set(false);
        return;
      }

      untracked(() => this.isLoading.set(true));
      const sub = this.ai.smartSearch(q, 24).subscribe({
        next: (res) => {
          this.results.set(res.items);
          this.intent.set(res.intent);
          this.isLoading.set(false);
        },
        error: () => {
          this.results.set([]);
          this.intent.set(null);
          this.isLoading.set(false);
        },
      });
      onCleanup(() => sub.unsubscribe());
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
