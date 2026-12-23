import { DatePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { CatalogService } from '../../../../core/services/catalog.service';
import { ToastService } from '../../../../core/services/toast.service';
import { StarRatingComponent } from '../../../../shared/components/star-rating/star-rating.component';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-admin-reviews',
  standalone: true,
  imports: [DatePipe, StarRatingComponent, StatusBadgeComponent],
  templateUrl: './admin-reviews.component.html',
})
export class AdminReviewsComponent {
  readonly catalog = inject(CatalogService);
  private readonly toast = inject(ToastService);

  constructor() {
    this.catalog.ensureAllReviewsLoaded();
  }

  setStatus(id: string, status: 'published' | 'hidden'): void {
    this.catalog.updateReviewStatus(id, status);
    this.toast.success('Review updated', `Status set to ${status}`);
  }
}
