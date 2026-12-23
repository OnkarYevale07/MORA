import { Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, Heart, ShoppingBag, Star, Truck, Tag } from 'lucide-angular';
import { Product } from '../../../core/models/catalog.model';
import { AuthService } from '../../../core/services/auth.service';
import { CartService } from '../../../core/services/cart.service';
import { WishlistService } from '../../../core/services/wishlist.service';
import { InrCurrencyPipe } from '../../pipes/inr-currency.pipe';

@Component({
  selector: 'app-product-card',
  standalone: true,
  imports: [RouterLink, LucideAngularModule, InrCurrencyPipe],
  templateUrl: './product-card.component.html',
  host: { class: 'block h-full' },
})
export class ProductCardComponent {
  private readonly cart = inject(CartService);
  private readonly wishlist = inject(WishlistService);
  readonly auth = inject(AuthService);

  readonly product = input.required<Product>();

  readonly isWishlisted = computed(() => this.wishlist.isWishlisted(this.product().id));
  readonly colorVariants = computed(() =>
    this.product().variants.filter((v) => v.active && v.colorHex).slice(0, 4)
  );
  readonly defaultAvailableVariant = computed(() =>
    this.product().variants.find((v) => v.active && v.stock > 0)
  );

  readonly Heart = Heart;
  readonly ShoppingBag = ShoppingBag;
  readonly Star = Star;
  readonly Truck = Truck;
  readonly Tag = Tag;

  toggleWishlist(event: Event): void {
    event.preventDefault();
    event.stopPropagation();
    this.wishlist.toggle(this.product().id, this.product().name);
  }

  quickAdd(event: Event): void {
    event.preventDefault();
    event.stopPropagation();
    (event.currentTarget as HTMLElement | null)?.blur();
    const variant = this.defaultAvailableVariant();
    if (variant) {
      this.cart.addToCart(this.product(), variant, 1, false);
    }
  }
}
