import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { LucideAngularModule, Lock, CheckCircle2 } from 'lucide-angular';
import { Address, PaymentMethod } from '../../core/models/order.model';
import { AuthService } from '../../core/services/auth.service';
import { CartService } from '../../core/services/cart.service';
import { OrderService } from '../../core/services/order.service';
import { ToastService } from '../../core/services/toast.service';
import { EmptyStateComponent } from '../../shared/components/empty-state/empty-state.component';
import { InrCurrencyPipe } from '../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, LucideAngularModule, EmptyStateComponent, InrCurrencyPipe],
  templateUrl: './checkout.component.html',
})
export class CheckoutComponent {
  readonly cart = inject(CartService);
  readonly auth = inject(AuthService);
  private readonly orderService = inject(OrderService);
  private readonly toast = inject(ToastService);
  private readonly fb = inject(FormBuilder);
  private readonly router = inject(Router);

  readonly Lock = Lock;
  readonly CheckCircle2 = CheckCircle2;

  readonly useNewAddress = signal(this.auth.addresses().length === 0);
  readonly selectedAddressId = signal<string | null>(
    this.auth.addresses().find((a) => a.isDefault)?.id ?? this.auth.addresses()[0]?.id ?? null
  );
  readonly submitting = signal(false);

  readonly paymentMethods: { id: PaymentMethod; label: string; desc: string }[] = [
    { id: 'upi', label: 'UPI (GPay / PhonePe)', desc: 'Simulated gateway redirect' },
    { id: 'card', label: 'Credit / Debit Card', desc: 'Simulated tokenized checkout' },
    { id: 'netbanking', label: 'NetBanking', desc: 'Simulated bank portal' },
    { id: 'cod', label: 'Cash on Delivery', desc: 'Pay upon delivery' },
  ];

  readonly checkoutForm = this.fb.group({
    fullName: [this.auth.currentUser()?.fullName ?? '', Validators.required],
    email: [this.auth.currentUser()?.email ?? '', [Validators.required, Validators.email]],
    phone: [this.auth.currentUser()?.phone ?? '', Validators.required],
    postalCode: ['', Validators.required],
    line1: ['', Validators.required],
    city: ['', Validators.required],
    state: ['', Validators.required],
    deliveryMethod: ['standard' as 'standard' | 'express', Validators.required],
    paymentMethod: ['upi' as PaymentMethod, Validators.required],
    acceptTerms: [true, Validators.requiredTrue],
  });

  selectAddress(addr: Address): void {
    this.selectedAddressId.set(addr.id);
    this.useNewAddress.set(false);
  }

  toggleNewAddress(): void {
    this.useNewAddress.update((v) => !v);
  }

  placeOrder(): void {
    if (!this.checkoutForm.value.acceptTerms) {
      this.toast.error('Please accept the Terms & Conditions to continue.');
      return;
    }

    let shippingAddress: Address | undefined;
    if (!this.useNewAddress() && this.selectedAddressId()) {
      shippingAddress = this.auth.addresses().find((a) => a.id === this.selectedAddressId());
    } else {
      const v = this.checkoutForm.value;
      if (!v.fullName || !v.email || !v.phone || !v.line1 || !v.city || !v.state || !v.postalCode) {
        this.toast.error('Incomplete shipping address', 'Please fill in all required shipping fields.');
        this.checkoutForm.markAllAsTouched();
        return;
      }
      shippingAddress = {
        id: `addr-${Date.now()}`,
        label: 'Shipping',
        fullName: v.fullName,
        phone: v.phone,
        line1: v.line1,
        city: v.city,
        state: v.state,
        postalCode: v.postalCode,
        country: 'India',
        isDefault: false,
      };
    }

    if (!shippingAddress) return;

    this.submitting.set(true);
    const user = this.auth.currentUser();
    const order = this.orderService.createOrder({
      customerId: user?.id ?? 'guest',
      customerName: shippingAddress.fullName,
      customerEmail: this.checkoutForm.value.email || user?.email || 'guest@example.com',
      items: this.cart.items(),
      summary: this.cart.summary(),
      shippingAddress,
      deliveryMethod: (this.checkoutForm.value.deliveryMethod as 'standard' | 'express') ?? 'standard',
      paymentMethod: (this.checkoutForm.value.paymentMethod as PaymentMethod) ?? 'upi',
      couponCode: this.cart.appliedCoupon()?.code,
    });

    this.cart.clearCart();
    this.submitting.set(false);
    this.router.navigate(['/order-confirmation', order.orderNumber]);
  }
}
