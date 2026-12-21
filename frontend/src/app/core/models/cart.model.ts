export interface CartItem {
  id: string;
  productId: string;
  variantId: string;
  sku: string;
  name: string;
  brandName: string;
  variantLabel: string;
  imageUrl: string;
  unitPrice: number;
  originalPrice?: number;
  quantity: number;
  maxStock: number;
  taxRatePercent: number;
}

export type DiscountType = 'percentage' | 'fixed';

export interface Coupon {
  id: string;
  code: string;
  description: string;
  discountType: DiscountType;
  value: number;
  minOrderAmount: number;
  maxDiscountAmount?: number;
  validFrom: string;
  validUntil: string;
  usageLimit: number;
  usedCount: number;
  active: boolean;
}

export interface CartSummary {
  itemCount: number;
  subtotal: number;
  productSavings: number;
  couponDiscount: number;
  shippingFee: number;
  taxAmount: number;
  total: number;
  freeShippingThreshold: number;
  amountToFreeShipping: number;
}
