import { HttpClient } from '@angular/common/http';
import { Injectable, effect, inject, signal } from '@angular/core';
import {
  HomepageContent,
  Promotion,
  ShippingZone,
  SupportTicket,
  TaxRule,
} from '../models/admin.model';
import { Coupon } from '../models/cart.model';
import { CustomerSummary, RoleDefinition } from '../models/user.model';
import { AuthService } from './auth.service';
import { ToastService } from './toast.service';

export interface AnalyticsSummary {
  totalRevenue: number;
  totalOrders: number;
  totalCustomers: number;
  activeProducts: number;
  lowStockVariants: number;
  pendingReturns: number;
  openTickets: number;
}

const DEFAULT_HOMEPAGE_CONTENT: HomepageContent = {
  announcementText: '',
  announcementEnabled: false,
  heroEyebrow: '',
  heroTitle: '',
  heroSubtitle: '',
  heroCtaLabel: 'Explore',
  heroCtaLink: '/catalog',
  heroImageUrl: '',
  editorialTitle: '',
  editorialBody: '',
};

@Injectable({ providedIn: 'root' })
export class AdminConfigService {
  private readonly http = inject(HttpClient);
  private readonly auth = inject(AuthService);
  private readonly toast = inject(ToastService);

  private readonly _customers = signal<CustomerSummary[]>([]);
  private readonly _coupons = signal<Coupon[]>([]);
  private readonly _promotions = signal<Promotion[]>([]);
  private readonly _shippingZones = signal<ShippingZone[]>([]);
  private readonly _taxRules = signal<TaxRule[]>([]);
  private readonly _homepageContent = signal<HomepageContent>(DEFAULT_HOMEPAGE_CONTENT);
  private readonly _roles = signal<RoleDefinition[]>([]);
  private readonly _tickets = signal<SupportTicket[]>([]);
  private readonly _analytics = signal<AnalyticsSummary | null>(null);

  readonly customers = this._customers.asReadonly();
  readonly coupons = this._coupons.asReadonly();
  readonly promotions = this._promotions.asReadonly();
  readonly shippingZones = this._shippingZones.asReadonly();
  readonly taxRules = this._taxRules.asReadonly();
  readonly homepageContent = this._homepageContent.asReadonly();
  readonly roles = this._roles.asReadonly();
  readonly tickets = this._tickets.asReadonly();
  readonly analytics = this._analytics.asReadonly();

  constructor() {
    this.loadStorefrontConfig();
    effect(() => {
      if (this.auth.isAdmin()) {
        this.loadStaffConfig();
      }
    });
  }

  loadStorefrontConfig(): void {
    this.http.get<HomepageContent>('/api/v1/homepage').subscribe({
      next: (content) => this._homepageContent.set(content),
    });
    this.http.get<Promotion[]>('/api/v1/promotions?activeOnly=true').subscribe({
      next: (list) => this._promotions.set(list.map((p) => ({ ...p, id: String(p.id) }))),
    });
    this.http.get<ShippingZone[]>('/api/v1/shipping-zones').subscribe({
      next: (list) => this._shippingZones.set(list.map((z) => ({ ...z, id: String(z.id) }))),
    });
  }

  loadStaffConfig(): void {
    this.http.get<CustomerSummary[]>('/api/v1/customers').subscribe({
      next: (list) => this._customers.set(list.map((c) => ({ ...c, id: String(c.id) }))),
    });
    this.http.get<Coupon[]>('/api/v1/coupons').subscribe({
      next: (list) => this._coupons.set(list.map((c) => ({ ...c, id: String(c.id) }))),
    });
    this.http.get<Promotion[]>('/api/v1/promotions').subscribe({
      next: (list) => this._promotions.set(list.map((p) => ({ ...p, id: String(p.id) }))),
    });
    this.http.get<TaxRule[]>('/api/v1/tax-rules').subscribe({
      next: (list) => this._taxRules.set(list.map((t) => ({ ...t, id: String(t.id) }))),
    });
    this.http.get<RoleDefinition[]>('/api/v1/roles').subscribe({
      next: (list) => this._roles.set(list.map((r) => ({ ...r, id: String(r.id) }))),
    });
    this.http.get<SupportTicket[]>('/api/v1/support/tickets').subscribe({
      next: (list) => this._tickets.set(list.map((t) => ({ ...t, id: String(t.id) }))),
    });
    this.http.get<AnalyticsSummary>('/api/v1/analytics').subscribe({
      next: (summary) => this._analytics.set(summary),
    });
  }

  toggleCustomerStatus(id: string): void {
    this.http.patch<CustomerSummary>(`/api/v1/customers/${id}/status`, {}).subscribe({
      next: (updated) => {
        const normalized = { ...updated, id: String(updated.id) };
        this._customers.update((list) =>
          list.map((c) => (c.id === normalized.id ? normalized : c))
        );
        this.toast.success('Customer status updated');
      },
    });
  }

  saveCoupon(coupon: Coupon): void {
    const numericId = Number(coupon.id);
    const isExisting = Number.isInteger(numericId) && numericId > 0 && !String(coupon.id).startsWith('cpn-');
    const payload = {
      code: coupon.code,
      description: coupon.description,
      discountType: coupon.discountType,
      value: coupon.value,
      minOrderAmount: coupon.minOrderAmount,
      maxDiscountAmount: coupon.maxDiscountAmount ?? null,
      validFrom: coupon.validFrom,
      validUntil: coupon.validUntil,
      usageLimit: coupon.usageLimit,
      active: coupon.active,
    };

    const req$ = isExisting
      ? this.http.put<Coupon>(`/api/v1/coupons/${numericId}`, payload)
      : this.http.post<Coupon>('/api/v1/coupons', payload);

    req$.subscribe({
      next: (saved) => {
        const normalized = { ...saved, id: String(saved.id) };
        this._coupons.update((list) =>
          isExisting ? list.map((c) => (c.id === normalized.id ? normalized : c)) : [normalized, ...list]
        );
        this.toast.success('Coupon saved', normalized.code);
      },
    });
  }

  deleteCoupon(id: string): void {
    this.http.delete(`/api/v1/coupons/${id}`).subscribe({
      next: () => {
        this._coupons.update((list) => list.filter((c) => c.id !== String(id)));
        this.toast.info('Coupon deleted');
      },
    });
  }

  savePromotion(promo: Promotion): void {
    const numericId = Number(promo.id);
    const isExisting = Number.isInteger(numericId) && numericId > 0 && !String(promo.id).startsWith('promo-');
    const payload = {
      name: promo.name,
      description: promo.description,
      discountType: promo.discountType,
      value: promo.value,
      targetCategory: promo.targetCategory ?? null,
      minSpend: promo.minSpend ?? null,
      startsAt: promo.startsAt,
      endsAt: promo.endsAt,
      active: promo.active,
    };

    const req$ = isExisting
      ? this.http.put<Promotion>(`/api/v1/promotions/${numericId}`, payload)
      : this.http.post<Promotion>('/api/v1/promotions', payload);

    req$.subscribe({
      next: (saved) => {
        const normalized = { ...saved, id: String(saved.id) };
        this._promotions.update((list) =>
          isExisting ? list.map((p) => (p.id === normalized.id ? normalized : p)) : [normalized, ...list]
        );
        this.toast.success('Promotion saved', normalized.name);
      },
    });
  }

  togglePromotion(id: string): void {
    this.http.patch<Promotion>(`/api/v1/promotions/${id}/toggle`, {}).subscribe({
      next: (updated) => {
        const normalized = { ...updated, id: String(updated.id) };
        this._promotions.update((list) =>
          list.map((p) => (p.id === normalized.id ? normalized : p))
        );
      },
    });
  }

  saveShippingZone(zone: ShippingZone): void {
    const numericId = Number(zone.id);
    const isExisting = Number.isInteger(numericId) && numericId > 0 && !String(zone.id).startsWith('zone-');
    const payload = {
      name: zone.name,
      regions: zone.regions,
      standardRate: zone.standardRate,
      expressRate: zone.expressRate,
      freeShippingThreshold: zone.freeShippingThreshold,
      estimatedDays: zone.estimatedDays,
      active: zone.active,
    };

    const req$ = isExisting
      ? this.http.put<ShippingZone>(`/api/v1/shipping-zones/${numericId}`, payload)
      : this.http.post<ShippingZone>('/api/v1/shipping-zones', payload);

    req$.subscribe({
      next: (saved) => {
        const normalized = { ...saved, id: String(saved.id) };
        this._shippingZones.update((list) =>
          isExisting ? list.map((z) => (z.id === normalized.id ? normalized : z)) : [...list, normalized]
        );
        this.toast.success('Shipping zone saved');
      },
    });
  }

  saveTaxRule(rule: TaxRule): void {
    const numericId = Number(rule.id);
    const isExisting = Number.isInteger(numericId) && numericId > 0 && !String(rule.id).startsWith('tax-');
    const payload = {
      name: rule.name,
      category: rule.category,
      hsnCode: rule.hsnCode,
      ratePercent: rule.ratePercent,
      inclusive: rule.inclusive,
      active: rule.active,
    };

    const req$ = isExisting
      ? this.http.put<TaxRule>(`/api/v1/tax-rules/${numericId}`, payload)
      : this.http.post<TaxRule>('/api/v1/tax-rules', payload);

    req$.subscribe({
      next: (saved) => {
        const normalized = { ...saved, id: String(saved.id) };
        this._taxRules.update((list) =>
          isExisting ? list.map((r) => (r.id === normalized.id ? normalized : r)) : [...list, normalized]
        );
        this.toast.success('Tax rule saved');
      },
    });
  }

  importCustomers(items: { fullName: string; email: string; phone: string; status: string }[]): void {
    this.http
      .post<{ importedCount: number; skippedCount: number; customers: CustomerSummary[] }>(
        '/api/v1/customers/import',
        { customers: items }
      )
      .subscribe({
        next: (res) => {
          if (res.customers.length > 0) {
            const normalized = res.customers.map((c) => ({ ...c, id: String(c.id) }));
            this._customers.update((list) => [...normalized, ...list]);
          }
          this.toast.success(
            'Customers imported',
            `Added ${res.importedCount}, skipped ${res.skippedCount} duplicate/invalid.`
          );
        },
      });
  }

  updateHomepageContent(content: HomepageContent): void {
    this.http.put<HomepageContent>('/api/v1/homepage', content).subscribe({
      next: (saved) => {
        this._homepageContent.set(saved);
        this.toast.success('Homepage content updated');
      },
    });
  }

  submitSupportTicket(ticket: Omit<SupportTicket, 'id' | 'status' | 'createdAt'>): void {
    this.http.post<SupportTicket>('/api/v1/support/tickets', ticket).subscribe({
      next: (created) => {
        const normalized = { ...created, id: String(created.id) };
        this._tickets.update((list) => [normalized, ...list]);
        this.toast.success('Support request received', 'We will reply within 24 business hours.');
      },
    });
  }
}
