import { Component, computed, effect, inject, signal, untracked } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, Minus, Plus, Trash2, ArrowRight, Heart, Truck } from 'lucide-angular';
import { CartItem } from '../../core/models/cart.model';
import { Product } from '../../core/models/catalog.model';
import { AiService } from '../../core/services/ai.service';
import { CartService } from '../../core/services/cart.service';
import { WishlistService } from '../../core/services/wishlist.service';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { ProductCardComponent } from '../../shared/components/product-card/product-card.component';
import { InrCurrencyPipe } from '../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [RouterLink, LucideAngularModule, EmptyStateComponent, ProductCardComponent, InrCurrencyPipe],
  templateUrl: './cart.component.html',
})
export class CartComponent {
  readonly cart = inject(CartService);
  private readonly wishlist = inject(WishlistService);
  private readonly ai = inject(AiService);

  readonly recommendations = signal<Product[]>([]);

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

  constructor() {
    effect((onCleanup) => {
      const firstId = this.cart.items()[0]?.productId;
      if (!firstId) {
        untracked(() => this.recommendations.set([]));
        return;
      }
      const sub = this.ai.getRecommendations(firstId, 4).subscribe({
        next: (res) => {
          const cartIds = new Set(this.cart.items().map((i) => i.productId));
          this.recommendations.set(res.items.filter((p) => !cartIds.has(p.id)).slice(0, 4));
        },
      });
      onCleanup(() => sub.unsubscribe());
    });
  }

  moveToWishlist(item: CartItem): void {
    if (!this.wishlist.isWishlisted(item.productId)) {
      this.wishlist.toggle(item.productId, item.name);
    }
    this.cart.removeItem(item.id);
  }
}
