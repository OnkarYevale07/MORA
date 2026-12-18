export type OrderStatus =
  | 'placed'
  | 'confirmed'
  | 'processing'
  | 'shipped'
  | 'out_for_delivery'
  | 'delivered'
  | 'cancelled'
  | 'returned'
  | 'refunded';

export type PaymentMethod = 'upi' | 'card' | 'netbanking' | 'cod';
export type PaymentStatus = 'pending' | 'paid' | 'failed' | 'refunded';

export interface Address {
  id: string;
  label: string;
  fullName: string;
  phone: string;
  line1: string;
  line2?: string;
  city: string;
  state: string;
  postalCode: string;
  country: string;
  isDefault: boolean;
}

export interface OrderItem {
  productId: string;
  variantId: string;
  sku: string;
  name: string;
  brandName: string;
  variantLabel: string;
  imageUrl: string;
  unitPrice: number;
  quantity: number;
  lineTotal: number;
}

export interface ShipmentEvent {
  status: OrderStatus;
  title: string;
  description: string;
  location?: string;
  timestamp: string;
}

export interface Order {
  id: string;
  orderNumber: string;
  customerId: string;
  customerName: string;
  customerEmail: string;
  items: OrderItem[];
  shippingAddress: Address;
  deliveryMethod: 'standard' | 'express';
  deliveryEstimate: string;
  trackingNumber?: string;
  carrier?: string;
  status: OrderStatus;
  paymentMethod: PaymentMethod;
  paymentStatus: PaymentStatus;
  couponCode?: string;
  subtotal: number;
  discountAmount: number;
  shippingFee: number;
  taxAmount: number;
  total: number;
  timeline: ShipmentEvent[];
  createdAt: string;
  updatedAt: string;
}

export type ReturnStatus = 'requested' | 'approved' | 'pickup_scheduled' | 'received' | 'refunded' | 'rejected';

export interface ReturnRequest {
  id: string;
  returnNumber: string;
  orderNumber: string;
  customerId: string;
  customerName: string;
  itemName: string;
  sku: string;
  quantity: number;
  reason: string;
  notes?: string;
  refundAmount: number;
  status: ReturnStatus;
  createdAt: string;
  updatedAt: string;
}
