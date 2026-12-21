import { Component, signal } from '@angular/core';
import { LucideAngularModule, ChevronDown } from 'lucide-angular';

@Component({
  selector: 'app-faq',
  standalone: true,
  imports: [LucideAngularModule],
  templateUrl: './faq.component.html',
})
export class FaqComponent {
  readonly openIdx = signal<number | null>(0);
  readonly ChevronDown = ChevronDown;

  readonly faqs = [
    {
      q: 'How long does shipping take?',
      a: 'Metro orders typically arrive in 1–3 business days. Rest of India deliveries take 3–6 business days. Express shipping is free on orders above ₹1,999.',
    },
    {
      q: 'Are prices inclusive of GST?',
      a: 'Yes. All displayed prices include applicable GST (5%, 12%, or 18% depending on category). You can download a GST invoice from your order details page.',
    },
    {
      q: 'What is your return and refund policy?',
      a: 'Unused items in original packaging can be returned within 14 days of delivery. Refunds are initiated to the original payment method after pickup inspection.',
    },
    {
      q: 'How do warranty claims work?',
      a: 'All electronics and carry goods carry their respective manufacturer or MORA studio warranty. Reach out via our Contact page with your order number.',
    },
  ];

  toggle(idx: number): void {
    this.openIdx.update((curr) => (curr === idx ? null : idx));
  }
}
