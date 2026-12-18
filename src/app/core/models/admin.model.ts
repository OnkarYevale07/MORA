export interface Promotion {
  id: string;
  name: string;
  description: string;
  discountType: 'percentage' | 'fixed' | 'free_shipping';
  value: number;
  targetCategory?: string;
  minSpend?: number;
  startsAt: string;
  endsAt: string;
  active: boolean;
}

export interface InventoryAdjustment {
  id: string;
  productId: string;
  productName: string;
  variantId: string;
  sku: string;
  variantLabel: string;
  previousStock: number;
  change: number;
  newStock: number;
  reason: 'restock' | 'sale' | 'damage' | 'audit' | 'return';
  notes: string;
  performedBy: string;
  createdAt: string;
}

export interface ShippingZone {
  id: string;
  name: string;
  regions: string;
  standardRate: number;
  expressRate: number;
  freeShippingThreshold: number;
  estimatedDays: string;
  active: boolean;
}

export interface TaxRule {
  id: string;
  name: string;
  category: string;
  hsnCode: string;
  ratePercent: number;
  inclusive: boolean;
  active: boolean;
}

export interface HomepageContent {
  announcementText: string;
  announcementEnabled: boolean;
  heroEyebrow: string;
  heroTitle: string;
  heroSubtitle: string;
  heroCtaLabel: string;
  heroCtaLink: string;
  heroImageUrl: string;
  editorialTitle: string;
  editorialBody: string;
}

export interface SupportTicket {
  id: string;
  name: string;
  email: string;
  orderNumber?: string;
  subject: string;
  message: string;
  status: 'open' | 'resolved';
  createdAt: string;
}
