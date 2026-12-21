import { Injectable, inject, signal } from '@angular/core';
import {
  MOCK_CUSTOMERS,
  MOCK_HOMEPAGE_CONTENT,
  MOCK_PROMOTIONS,
  MOCK_ROLES,
  MOCK_SHIPPING_ZONES,
  MOCK_SUPPORT_TICKETS,
  MOCK_TAX_RULES,
} from '../data/mock-admin.data';
import { MOCK_COUPONS } from '../data/mock-orders.data';
import {
  HomepageContent,
  Promotion,
  ShippingZone,
  SupportTicket,
  TaxRule,
} from '../models/admin.model';
import { Coupon } from '../models/cart.model';
import { CustomerSummary, RoleDefinition } from '../models/user.model';
import { ToastService } from './toast.service';

@Injectable({ providedIn: 'root' })
export class AdminConfigService {
  private readonly toast = inject(ToastService);

  private readonly _customers = signal<CustomerSummary[]>(structuredClone(MOCK_CUSTOMERS));
  private readonly _coupons = signal<Coupon[]>(structuredClone(MOCK_COUPONS));
  private readonly _promotions = signal<Promotion[]>(structuredClone(MOCK_PROMOTIONS));
  private readonly _shippingZones = signal<ShippingZone[]>(structuredClone(MOCK_SHIPPING_ZONES));
  private readonly _taxRules = signal<TaxRule[]>(structuredClone(MOCK_TAX_RULES));
  private readonly _homepageContent = signal<HomepageContent>(structuredClone(MOCK_HOMEPAGE_CONTENT));
  private readonly _roles = signal<RoleDefinition[]>(structuredClone(MOCK_ROLES));
  private readonly _tickets = signal<SupportTicket[]>(structuredClone(MOCK_SUPPORT_TICKETS));

  readonly customers = this._customers.asReadonly();
  readonly coupons = this._coupons.asReadonly();
  readonly promotions = this._promotions.asReadonly();
  readonly shippingZones = this._shippingZones.asReadonly();
  readonly taxRules = this._taxRules.asReadonly();
  readonly homepageContent = this._homepageContent.asReadonly();
  readonly roles = this._roles.asReadonly();
  readonly tickets = this._tickets.asReadonly();

  toggleCustomerStatus(id: string): void {
    this._customers.update((list) =>
      list.map((c) =>
        c.id === id ? { ...c, status: c.status === 'active' ? 'suspended' : 'active' } : c
      )
    );
    this.toast.success('Customer status updated');
  }

  saveCoupon(coupon: Coupon): void {
    const exists = this._coupons().some((c) => c.id === coupon.id);
    if (exists) {
      this._coupons.update((list) => list.map((c) => (c.id === coupon.id ? coupon : c)));
    } else {
      this._coupons.update((list) => [coupon, ...list]);
    }
    this.toast.success('Coupon saved', coupon.code);
  }

  deleteCoupon(id: string): void {
    this._coupons.update((list) => list.filter((c) => c.id !== id));
    this.toast.info('Coupon deleted');
  }

  savePromotion(promo: Promotion): void {
    const exists = this._promotions().some((p) => p.id === promo.id);
    if (exists) {
      this._promotions.update((list) => list.map((p) => (p.id === promo.id ? promo : p)));
    } else {
      this._promotions.update((list) => [promo, ...list]);
    }
    this.toast.success('Promotion saved', promo.name);
  }

  togglePromotion(id: string): void {
    this._promotions.update((list) =>
      list.map((p) => (p.id === id ? { ...p, active: !p.active } : p))
    );
  }

  saveShippingZone(zone: ShippingZone): void {
    const exists = this._shippingZones().some((z) => z.id === zone.id);
    if (exists) {
      this._shippingZones.update((list) => list.map((z) => (z.id === zone.id ? zone : z)));
    } else {
      this._shippingZones.update((list) => [...list, zone]);
    }
    this.toast.success('Shipping zone saved');
  }

  saveTaxRule(rule: TaxRule): void {
    const exists = this._taxRules().some((r) => r.id === rule.id);
    if (exists) {
      this._taxRules.update((list) => list.map((r) => (r.id === rule.id ? rule : r)));
    } else {
      this._taxRules.update((list) => [...list, rule]);
    }
    this.toast.success('Tax rule saved');
  }

  updateHomepageContent(content: HomepageContent): void {
    this._homepageContent.set(content);
    this.toast.success('Homepage content updated');
  }

  submitSupportTicket(ticket: Omit<SupportTicket, 'id' | 'status' | 'createdAt'>): void {
    const created: SupportTicket = {
      ...ticket,
      id: `tkt-${Date.now()}`,
      status: 'open',
      createdAt: new Date().toISOString(),
    };
    this._tickets.update((list) => [created, ...list]);
    this.toast.success('Support request received', 'We will reply within 24 business hours.');
  }
}
