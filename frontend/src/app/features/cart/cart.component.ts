import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { LucideAngularModule, Minus, Plus, Trash2, Tag, ArrowRight } from 'lucide-angular';
import { AdminConfigService } from '../../core/services/admin-config.service';
import { CartService } from '../../core/services/cart.service';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { InrCurrencyPipe } from '../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [RouterLink, FormsModule, LucideAngularModule, EmptyStateComponent, InrCurrencyPipe],
  templateUrl: './cart.component.html',
})
export class CartComponent {
  readonly cart = inject(CartService);
  private readonly adminConfig = inject(AdminConfigService);

  couponInput = '';
  readonly couponFeedback = signal<{ ok: boolean; message: string } | null>(null);

  readonly Minus = Minus;
  readonly Plus = Plus;
  readonly Trash2 = Trash2;
  readonly Tag = Tag;
  readonly ArrowRight = ArrowRight;

  applyCoupon(): void {
    const res = this.cart.applyCoupon(this.couponInput, this.adminConfig.coupons());
    this.couponFeedback.set(res);
  }
}
