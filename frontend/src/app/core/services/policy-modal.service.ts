import { computed, Injectable, signal } from '@angular/core';

export type PolicyType = 'privacy' | 'terms' | 'returns';

export interface PolicyDocument {
  title: string;
  updatedAt: string;
  sections: { heading: string; body: string }[];
}

const POLICY_DOCS: Record<PolicyType, PolicyDocument> = {
  terms: {
    title: 'Terms & Conditions',
    updatedAt: 'December 2026',
    sections: [
      {
        heading: '1. Overview',
        body: 'By accessing or purchasing from MORA, you agree to these terms of service governing catalog availability, pricing, and order fulfillment.',
      },
      {
        heading: '2. Pricing & Taxes',
        body: 'All prices are listed in Indian Rupees (INR) inclusive of GST. Promotional coupons are subject to minimum basket value and validity dates.',
      },
      {
        heading: '3. Order Acceptance',
        body: 'Orders are confirmed upon successful payment verification and inventory allocation. In rare cases of stock discrepancy, full refunds are issued.',
      },
    ],
  },
  returns: {
    title: 'Return & Refund Policy',
    updatedAt: 'December 2026',
    sections: [
      {
        heading: '1. 14-Day Return Window',
        body: 'Eligible items may be returned within 14 days of delivery provided they are unused, unwashed, and in original packaging with all accessories.',
      },
      {
        heading: '2. Return Process',
        body: 'Submit a return request from My Account → My Orders or Return Requests. Our courier partner will schedule a pickup within 48 hours.',
      },
      {
        heading: '3. Refunds',
        body: 'Refunds are processed to the original payment method within 5–7 business days after quality inspection at our fulfillment hub.',
      },
    ],
  },
  privacy: {
    title: 'Privacy Policy',
    updatedAt: 'December 2026',
    sections: [
      {
        heading: '1. Data We Collect',
        body: 'We collect only the information required to fulfill your orders, including your name, delivery address, contact details, and order history.',
      },
      {
        heading: '2. Payment Security',
        body: 'MORA never stores raw card numbers, CVV codes, or UPI PINs. All payments are processed through PCI-DSS compliant gateway providers.',
      },
      {
        heading: '3. Your Rights',
        body: 'You may update your profile, manage notification preferences, or request account deletion at any time from Account Settings.',
      },
    ],
  },
};

@Injectable({ providedIn: 'root' })
export class PolicyModalService {
  readonly activePolicy = signal<PolicyType | null>(null);
  readonly activeDocument = computed<PolicyDocument | null>(() => {
    const type = this.activePolicy();
    return type ? POLICY_DOCS[type] : null;
  });

  open(type: PolicyType): void {
    this.activePolicy.set(type);
  }

  close(): void {
    this.activePolicy.set(null);
  }
}
