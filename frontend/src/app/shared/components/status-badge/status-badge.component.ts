import { Component, computed, input } from '@angular/core';

@Component({
  selector: 'app-status-badge',
  standalone: true,
  templateUrl: './status-badge.component.html',
})
export class StatusBadgeComponent {
  readonly status = input.required<string>();

  readonly displayLabel = computed(() => this.status().replace(/_/g, ' '));

  readonly tone = computed<'success' | 'warning' | 'danger' | 'info' | 'neutral'>(() => {
    const s = this.status().toLowerCase();
    if (['delivered', 'active', 'paid', 'published', 'approved', 'resolved', 'in_stock'].includes(s)) {
      return 'success';
    }
    if (['placed', 'confirmed', 'processing', 'pending', 'requested', 'pickup_scheduled', 'draft', 'open'].includes(s)) {
      return 'warning';
    }
    if (['cancelled', 'failed', 'rejected', 'suspended', 'out_of_stock', 'hidden', 'flagged'].includes(s)) {
      return 'danger';
    }
    if (['shipped', 'out_for_delivery', 'received', 'refunded'].includes(s)) {
      return 'info';
    }
    return 'neutral';
  });

  readonly badgeClasses = computed(() => {
    switch (this.tone()) {
      case 'success':
        return 'border-emerald-200 bg-emerald-50 text-emerald-800';
      case 'warning':
        return 'border-amber-200 bg-amber-50 text-amber-800';
      case 'danger':
        return 'border-red-200 bg-red-50 text-red-800';
      case 'info':
        return 'border-sky-200 bg-sky-50 text-sky-800';
      default:
        return 'border-zinc-200 bg-zinc-100 text-zinc-700';
    }
  });

  readonly dotClasses = computed(() => {
    switch (this.tone()) {
      case 'success':
        return 'bg-emerald-600';
      case 'warning':
        return 'bg-amber-600';
      case 'danger':
        return 'bg-red-600';
      case 'info':
        return 'bg-sky-600';
      default:
        return 'bg-zinc-500';
    }
  });
}
