import { Injectable, inject, signal } from '@angular/core';
import { MOCK_ORDERS, MOCK_RETURNS } from '../data/mock-orders.data';
import { CartItem, CartSummary } from '../models/cart.model';
import {
  Address,
  Order,
  OrderStatus,
  PaymentMethod,
  ReturnRequest,
  ReturnStatus,
} from '../models/order.model';
import { ToastService } from './toast.service';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private readonly toast = inject(ToastService);

  private readonly _orders = signal<Order[]>(structuredClone(MOCK_ORDERS));
  private readonly _returns = signal<ReturnRequest[]>(structuredClone(MOCK_RETURNS));

  readonly orders = this._orders.asReadonly();
  readonly returns = this._returns.asReadonly();

  getOrderByNumber(orderNumber: string): Order | undefined {
    return this._orders().find((o) => o.orderNumber === orderNumber);
  }

  getCustomerOrders(customerId: string): Order[] {
    return this._orders().filter((o) => o.customerId === customerId);
  }

  createOrder(params: {
    customerId: string;
    customerName: string;
    customerEmail: string;
    items: CartItem[];
    summary: CartSummary;
    shippingAddress: Address;
    deliveryMethod: 'standard' | 'express';
    paymentMethod: PaymentMethod;
    couponCode?: string;
  }): Order {
    const now = new Date().toISOString();
    const num = Math.floor(1100 + Math.random() * 8800);
    const orderNumber = `MORA-2026-${num}`;
    const expressFee = params.deliveryMethod === 'express' && params.summary.shippingFee > 0 ? 100 : 0;

    const order: Order = {
      id: `ord-${Date.now()}`,
      orderNumber,
      customerId: params.customerId,
      customerName: params.customerName,
      customerEmail: params.customerEmail,
      items: params.items.map((i) => ({
        productId: i.productId,
        variantId: i.variantId,
        sku: i.sku,
        name: i.name,
        brandName: i.brandName,
        variantLabel: i.variantLabel,
        imageUrl: i.imageUrl,
        unitPrice: i.unitPrice,
        quantity: i.quantity,
        lineTotal: i.unitPrice * i.quantity,
      })),
      shippingAddress: params.shippingAddress,
      deliveryMethod: params.deliveryMethod,
      deliveryEstimate: params.deliveryMethod === 'express' ? '1–2 business days' : '3–5 business days',
      status: 'placed',
      paymentMethod: params.paymentMethod,
      paymentStatus: params.paymentMethod === 'cod' ? 'pending' : 'paid',
      couponCode: params.couponCode,
      subtotal: params.summary.subtotal,
      discountAmount: params.summary.couponDiscount,
      shippingFee: params.summary.shippingFee + expressFee,
      taxAmount: params.summary.taxAmount,
      total: params.summary.total + expressFee,
      timeline: [
        {
          status: 'placed',
          title: 'Order Placed',
          description: 'Order received and awaiting confirmation.',
          timestamp: now,
        },
      ],
      createdAt: now,
      updatedAt: now,
    };

    this._orders.update((list) => [order, ...list]);
    return order;
  }

  updateOrderStatus(orderNumber: string, status: OrderStatus, note?: string): void {
    const now = new Date().toISOString();
    const labelMap: Record<OrderStatus, string> = {
      placed: 'Order Placed',
      confirmed: 'Order Confirmed',
      processing: 'Preparing Shipment',
      shipped: 'Shipped',
      out_for_delivery: 'Out for Delivery',
      delivered: 'Delivered',
      cancelled: 'Cancelled',
      returned: 'Returned',
      refunded: 'Refunded',
    };

    this._orders.update((list) =>
      list.map((o) => {
        if (o.orderNumber !== orderNumber) return o;
        return {
          ...o,
          status,
          updatedAt: now,
          timeline: [
            ...o.timeline,
            {
              status,
              title: labelMap[status],
              description: note || `Order marked as ${labelMap[status].toLowerCase()}.`,
              timestamp: now,
            },
          ],
        };
      })
    );
    this.toast.success('Order updated', `${orderNumber} → ${labelMap[status]}`);
  }

  createReturnRequest(req: Omit<ReturnRequest, 'id' | 'returnNumber' | 'status' | 'createdAt' | 'updatedAt'>): ReturnRequest {
    const now = new Date().toISOString();
    const created: ReturnRequest = {
      ...req,
      id: `ret-${Date.now()}`,
      returnNumber: `RET-2026-${Math.floor(100 + Math.random() * 899)}`,
      status: 'requested',
      createdAt: now,
      updatedAt: now,
    };
    this._returns.update((list) => [created, ...list]);
    this.toast.success('Return request submitted', created.returnNumber);
    return created;
  }

  updateReturnStatus(returnId: string, status: ReturnStatus): void {
    this._returns.update((list) =>
      list.map((r) => (r.id === returnId ? { ...r, status, updatedAt: new Date().toISOString() } : r))
    );
    this.toast.success('Return status updated', `Status changed to ${status}`);
  }
}
