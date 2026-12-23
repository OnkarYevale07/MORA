import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, effect, inject, signal } from '@angular/core';
import { Observable, map, tap } from 'rxjs';
import { CartItem, CartSummary } from '../models/cart.model';
import {
  Address,
  Order,
  OrderStatus,
  PaymentMethod,
  ReturnRequest,
  ReturnStatus,
} from '../models/order.model';
import { AuthService } from './auth.service';
import { ToastService } from './toast.service';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);

  private readonly _orders = signal<Order[]>([]);
  private readonly _returns = signal<ReturnRequest[]>([]);

  readonly orders = this._orders.asReadonly();
  readonly returns = this._returns.asReadonly();

  constructor() {
    effect(() => {
      if (!this.auth.isAuthenticated()) {
        this._orders.set([]);
        this._returns.set([]);
      }
    });
  }

  loadOrders(all = false): void {
    if (!this.auth.isAuthenticated()) return;
    const params = new HttpParams().set('all', String(all));
    this.http.get<Order[]>('/api/v1/orders', { params }).subscribe({
      next: (list) => this._orders.set(list.map((o) => this.normalizeOrder(o))),
    });
  }

  loadReturns(all = false): void {
    if (!this.auth.isAuthenticated()) return;
    const params = new HttpParams().set('all', String(all));
    this.http.get<ReturnRequest[]>('/api/v1/returns', { params }).subscribe({
      next: (list) => this._returns.set(list.map((r) => this.normalizeReturn(r))),
    });
  }

  getOrderByNumber(orderNumber: string): Order | undefined {
    const found = this._orders().find((o) => o.orderNumber === orderNumber);
    if (!found && orderNumber && this.auth.isAuthenticated()) {
      this.http.get<Order>(`/api/v1/orders/${encodeURIComponent(orderNumber)}`).subscribe({
        next: (order) => {
          const normalized = this.normalizeOrder(order);
          this._orders.update((list) =>
            list.some((o) => o.orderNumber === normalized.orderNumber)
              ? list.map((o) => (o.orderNumber === normalized.orderNumber ? normalized : o))
              : [normalized, ...list]
          );
        },
      });
    }
    return found;
  }

  getCustomerOrders(customerId: string): Order[] {
    return this._orders().filter((o) => o.customerId === String(customerId));
  }

  createOrderAsync(params: {
    customerId: string;
    customerName: string;
    customerEmail: string;
    items: CartItem[];
    summary: CartSummary;
    shippingAddress: Address;
    deliveryMethod: 'standard' | 'express';
    paymentMethod: PaymentMethod;
    couponCode?: string;
  }): Observable<Order> {
    const payload = {
      items: params.items.map((i) => ({
        productId: Number(i.productId),
        variantId: Number(i.variantId),
        quantity: i.quantity,
      })),
      shippingAddress: {
        label: params.shippingAddress.label,
        fullName: params.shippingAddress.fullName,
        phone: params.shippingAddress.phone,
        line1: params.shippingAddress.line1,
        line2: params.shippingAddress.line2 ?? null,
        city: params.shippingAddress.city,
        state: params.shippingAddress.state,
        postalCode: params.shippingAddress.postalCode,
        country: params.shippingAddress.country || 'India',
      },
      deliveryMethod: params.deliveryMethod,
      paymentMethod: params.paymentMethod,
      couponCode: params.couponCode ?? null,
      clearCart: true,
    };

    return this.http.post<Order>('/api/v1/orders', payload).pipe(
      map((o) => this.normalizeOrder(o)),
      tap((order) => this._orders.update((list) => [order, ...list]))
    );
  }

  updateOrderStatus(orderNumber: string, status: OrderStatus, note?: string): void {
    this.http
      .patch<Order>(`/api/v1/orders/${encodeURIComponent(orderNumber)}/status`, {
        status,
        note: note ?? null,
      })
      .subscribe({
        next: (updated) => {
          const normalized = this.normalizeOrder(updated);
          this._orders.update((list) =>
            list.map((o) => (o.orderNumber === normalized.orderNumber ? normalized : o))
          );
          this.toast.success('Order updated', `${orderNumber} → ${status}`);
        },
      });
  }

  cancelOrder(orderNumber: string, reason?: string): void {
    this.http
      .post<Order>(`/api/v1/orders/${encodeURIComponent(orderNumber)}/cancel`, { reason: reason ?? null })
      .subscribe({
        next: (updated) => {
          const normalized = this.normalizeOrder(updated);
          this._orders.update((list) =>
            list.map((o) => (o.orderNumber === normalized.orderNumber ? normalized : o))
          );
          this.toast.info('Order cancelled', orderNumber);
        },
      });
  }

  getReturnForOrder(orderNumber: string): ReturnRequest | undefined {
    return this._returns().find(
      (r) => r.orderNumber === orderNumber && r.status !== 'rejected'
    );
  }

  createReturnRequest(
    req: Omit<ReturnRequest, 'id' | 'returnNumber' | 'status' | 'createdAt' | 'updatedAt'>
  ): Observable<ReturnRequest> {
    return this.http
      .post<ReturnRequest>('/api/v1/returns', {
        orderNumber: req.orderNumber,
        itemName: req.itemName,
        sku: req.sku,
        quantity: req.quantity,
        reason: req.reason,
        notes: req.notes ?? null,
        refundAmount: req.refundAmount,
      })
      .pipe(
        map((created) => this.normalizeReturn(created)),
        tap((normalized) => {
          this._returns.update((list) => [normalized, ...list]);
          this.toast.success('Return request submitted', normalized.returnNumber);
        })
      );
  }

  updateReturnStatus(returnId: string, status: ReturnStatus): void {
    this.http
      .patch<ReturnRequest>(`/api/v1/returns/${returnId}/status`, { status })
      .subscribe({
        next: (updated) => {
          const normalized = this.normalizeReturn(updated);
          this._returns.update((list) =>
            list.map((r) => (r.id === normalized.id ? normalized : r))
          );
          this.toast.success('Return status updated', `Status changed to ${status}`);
        },
      });
  }

  private normalizeOrder(o: Order): Order {
    return {
      ...o,
      id: String(o.id),
      customerId: String(o.customerId),
      items: (o.items ?? []).map((i) => ({
        ...i,
        productId: String(i.productId),
        variantId: String(i.variantId),
      })),
    };
  }

  private normalizeReturn(r: ReturnRequest): ReturnRequest {
    return {
      ...r,
      id: String(r.id),
      customerId: String(r.customerId),
    };
  }
}
