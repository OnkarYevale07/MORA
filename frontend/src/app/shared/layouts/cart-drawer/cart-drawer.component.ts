import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { LucideAngularModule, Minus, Plus, ShoppingBag, Trash2, X, ArrowRight } from 'lucide-angular';
import { CartService } from '../../../core/services/cart.service';
import { InrCurrencyPipe } from '../../pipes/inr-currency.pipe';

@Component({
  selector: 'app-cart-drawer',
  standalone: true,
  imports: [RouterLink, LucideAngularModule, InrCurrencyPipe],
  templateUrl: './cart-drawer.component.html',
})
export class CartDrawerComponent {
  readonly cart = inject(CartService);
  private readonly router = inject(Router);

  readonly ShoppingBag = ShoppingBag;
  readonly X = X;
  readonly Minus = Minus;
  readonly Plus = Plus;
  readonly Trash2 = Trash2;
  readonly ArrowRight = ArrowRight;

  goToCheckout(): void {
    this.cart.closeDrawer();
    this.router.navigate(['/checkout']);
  }
}
