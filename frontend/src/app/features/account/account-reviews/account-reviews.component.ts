import { DatePipe } from '@angular/common';
import { Component, computed, inject } from '@angular/core';
import { AuthService } from '../../../core/services/auth.service';
import { CatalogService } from '../../../core/services/catalog.service';
import { EmptyStateComponent } from '../../../shared/components/empty-state/empty-state.component';
import { StarRatingComponent } from '../../../shared/components/star-rating/star-rating.component';

@Component({
  selector: 'app-account-reviews',
  standalone: true,
  imports: [DatePipe, EmptyStateComponent, StarRatingComponent],
  templateUrl: './account-reviews.component.html',
})
export class AccountReviewsComponent {
  private readonly auth = inject(AuthService);
  private readonly catalog = inject(CatalogService);

  constructor() {
    this.catalog.ensureAllReviewsLoaded();
  }

  readonly myReviews = computed(() => {
    const uid = this.auth.currentUser()?.id ?? 'cust-1';
    return this.catalog.reviews().filter((r) => r.customerId === uid);
  });
}
