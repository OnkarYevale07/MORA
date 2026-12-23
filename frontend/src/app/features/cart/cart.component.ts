import { Component, computed, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, Minus, Plus, Trash2, ArrowRight, Heart, Truck } from 'lucide-angular';
import { CartItem } from '../../core/models/cart.model';
import { CartService } from '../../core/services/cart.service';
import { WishlistService } from '../../core/services/wishlist.service';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { InrCurrencyPipe } from '../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [RouterLink, LucideAngularModule, EmptyStateComponent, InrCurrencyPipe],
  templateUrl: './cart.component.html',
})
export class CartComponent {
  readonly cart = inject(CartService);
  private readonly wishlist = inject(WishlistService);

  readonly Minus = Minus;
  readonly Plus = Plus;
  readonly Trash2 = Trash2;
  readonly ArrowRight = ArrowRight;
  readonly Heart = Heart;
  readonly Truck = Truck;

  readonly freeShippingProgress = computed(() => {
    const s = this.cart.summary();
    if (s.freeShippingThreshold <= 0) return 100;
    const paid = s.freeShippingThreshold - s.amountToFreeShipping;
    return Math.min(100, Math.max(0, Math.round((paid / s.freeShippingThreshold) * 100)));
  });

  moveToWishlist(item: CartItem): void {
    if (!this.wishlist.isWishlisted(item.productId)) {
      this.wishlist.toggle(item.productId, item.name);
    }
    this.cart.removeItem(item.id);
  }
}
