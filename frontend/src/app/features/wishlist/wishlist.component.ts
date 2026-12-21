import { Component, inject } from '@angular/core';
import { ProductCardComponent } from '../../shared/components/product-card/product-card.component';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { WishlistService } from '../../core/services/wishlist.service';

@Component({
  selector: 'app-wishlist',
  standalone: true,
  imports: [ProductCardComponent, EmptyStateComponent],
  templateUrl: './wishlist.component.html',
})
export class WishlistComponent {
  readonly wishlist = inject(WishlistService);
}
