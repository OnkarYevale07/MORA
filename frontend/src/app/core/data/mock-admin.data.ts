import {
  HomepageContent,
  InventoryAdjustment,
  Promotion,
  ShippingZone,
  SupportTicket,
  TaxRule,
} from '../models/admin.model';
import { CustomerSummary, RoleDefinition } from '../models/user.model';

export const MOCK_CUSTOMERS: CustomerSummary[] = [
  {
    id: 'cust-1',
    fullName: 'Aarav Mehta',
    email: 'aarav.mehta@example.com',
    phone: '+91 98765 43210',
    status: 'active',
    totalOrders: 6,
    totalSpent: 64290,
    lastOrderAt: '2026-12-16T11:20:00Z',
    joinedAt: '2026-02-14T08:00:00Z',
  },
  {
    id: 'cust-2',
    fullName: 'Sneha Iyer',
    email: 'sneha.iyer@example.com',
    phone: '+91 99001 12233',
    status: 'active',
    totalOrders: 3,
    totalSpent: 28450,
    lastOrderAt: '2026-12-18T05:00:00Z',
    joinedAt: '2026-05-03T12:15:00Z',
  },
  {
    id: 'cust-3',
    fullName: 'Rohan Kapoor',
    email: 'rohan.kapoor@example.com',
    phone: '+91 98111 44556',
    status: 'active',
    totalOrders: 2,
    totalSpent: 9840,
    lastOrderAt: '2026-11-29T17:45:00Z',
    joinedAt: '2026-07-19T09:30:00Z',
  },
  {
    id: 'cust-4',
    fullName: 'Diya Nair',
    email: 'diya.nair@example.com',
    phone: '+91 97400 88776',
    status: 'suspended',
    totalOrders: 1,
    totalSpent: 1499,
    lastOrderAt: '2026-09-02T10:10:00Z',
    joinedAt: '2026-09-01T14:00:00Z',
  },
];

export const MOCK_PROMOTIONS: Promotion[] = [
  {
    id: 'promo-1',
    name: 'Free Express Shipping Above ₹1,999',
    description: 'Automatic free express shipping on all qualifying baskets.',
    discountType: 'free_shipping',
    value: 0,
    minSpend: 1999,
    startsAt: '2026-01-01',
    endsAt: '2027-12-31',
    active: true,
  },
  {
    id: 'promo-2',
    name: 'Workspace Bundle Savings',
    description: '10% automatic discount when spending ₹15,000+ in Workspace & Tech.',
    discountType: 'percentage',
    value: 10,
    targetCategory: 'Workspace & Tech',
    minSpend: 15000,
    startsAt: '2026-11-01',
    endsAt: '2026-12-31',
    active: true,
  },
];

export const MOCK_INVENTORY_ADJUSTMENTS: InventoryAdjustment[] = [
  {
    id: 'adj-1',
    productId: 'prod-101',
    productName: 'Q1 Pro Wireless Mechanical Keyboard',
    variantId: 'var-101-a',
    sku: 'KC-Q1P-BLK-BRN',
    variantLabel: 'Carbon Black · Tactile Brown',
    previousStock: 10,
    change: 8,
    newStock: 18,
    reason: 'restock',
    notes: 'PO #2026-441 received at Bengaluru Hub',
    performedBy: 'Admin User',
    createdAt: '2026-12-15T11:30:00Z',
  },
  {
    id: 'adj-2',
    productId: 'prod-105',
    productName: 'WH-1000XM5 Noise Cancelling Headphones',
    variantId: 'var-105-b',
    sku: 'SNY-XM5-SLV',
    variantLabel: 'Platinum Silver',
    previousStock: 4,
    change: -1,
    newStock: 3,
    reason: 'damage',
    notes: 'Damaged outer packaging during transit inspection',
    performedBy: 'Catalog Manager',
    createdAt: '2026-12-17T14:10:00Z',
  },
];

export const MOCK_SHIPPING_ZONES: ShippingZone[] = [
  {
    id: 'ship-1',
    name: 'Metro Cities (BLR, BOM, DEL, MAA, HYD)',
    regions: 'Karnataka, Maharashtra, Delhi NCR, Tamil Nadu, Telangana',
    standardRate: 99,
    expressRate: 199,
    freeShippingThreshold: 1999,
    estimatedDays: '1–3 business days',
    active: true,
  },
  {
    id: 'ship-2',
    name: 'Rest of India',
    regions: 'All other serviceable PIN codes',
    standardRate: 149,
    expressRate: 299,
    freeShippingThreshold: 2499,
    estimatedDays: '3–6 business days',
    active: true,
  },
];

export const MOCK_TAX_RULES: TaxRule[] = [
  { id: 'tax-1', name: 'Electronics & Audio GST', category: 'Workspace & Tech, Audio', hsnCode: '8518 / 8471', ratePercent: 18, inclusive: true, active: true },
  { id: 'tax-2', name: 'Home & Drinkware GST', category: 'Home & Living', hsnCode: '7323', ratePercent: 12, inclusive: true, active: true },
  { id: 'tax-3', name: 'Apparel GST (Below ₹2,500)', category: 'Apparel', hsnCode: '6109', ratePercent: 5, inclusive: true, active: true },
];

export const MOCK_HOMEPAGE_CONTENT: HomepageContent = {
  announcementText: 'Free express shipping on orders above ₹1,999 · 14-day easy returns · 100% genuine brands',
  announcementEnabled: true,
  heroEyebrow: 'Season Sale · Up to 25% Off',
  heroTitle: 'Everything you need, curated across tech, fashion, home & more.',
  heroSubtitle:
    'Shop top-rated electronics, everyday fashion, skincare, home essentials, and travel gear — with transparent GST pricing and fast delivery.',
  heroCtaLabel: 'Shop All Deals',
  heroCtaLink: '/products',
  heroImageUrl: 'https://images.unsplash.com/photo-1483985988635-f6773fa5c1b5?auto=format&fit=crop&w=1400&q=80',
  editorialTitle: 'Shop smarter with verified quality',
  editorialBody:
    'Every product on MORA is sourced from authorized brand partners with clear warranty coverage, honest customer reviews, and 14-day hassle-free returns.',
};

export const MOCK_ROLES: RoleDefinition[] = [
  {
    id: 'role-admin',
    role: 'admin',
    name: 'Administrator',
    description: 'Full access to catalog, orders, promotions, configuration, reports, and role administration.',
    permissions: ['catalog.write', 'inventory.write', 'orders.manage', 'returns.approve', 'promotions.manage', 'reports.export', 'roles.manage', 'settings.write'],
    userCount: 2,
  },
  {
    id: 'role-catalog',
    role: 'catalog_manager',
    name: 'Catalog & Inventory Manager',
    description: 'Manage products, variants, categories, brands, and stock adjustments.',
    permissions: ['catalog.write', 'inventory.write', 'reviews.moderate'],
    userCount: 3,
  },
  {
    id: 'role-support',
    role: 'support',
    name: 'Customer Support',
    description: 'View customer orders, assist with fulfillment tracking, and review return requests.',
    permissions: ['orders.read', 'orders.status', 'returns.review', 'customers.read'],
    userCount: 5,
  },
];

export const MOCK_SUPPORT_TICKETS: SupportTicket[] = [
  {
    id: 'tkt-1',
    name: 'Rohan Kapoor',
    email: 'rohan.kapoor@example.com',
    orderNumber: 'MORA-2026-1011',
    subject: 'GST Invoice copy needed',
    message: 'Could you please re-send the GST tax invoice for my company reimbursement?',
    status: 'resolved',
    createdAt: '2026-12-11T09:00:00Z',
  },
];
