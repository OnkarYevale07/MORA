import { DatePipe } from '@angular/common';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AdminConfigService } from '../../../../core/services/admin-config.service';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-customers',
  standalone: true,
  imports: [FormsModule, DatePipe, StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './admin-customers.component.html',
})
export class AdminCustomersComponent {
  readonly adminConfig = inject(AdminConfigService);
  search = signal('');

  readonly filtered = computed(() => {
    const q = this.search().trim().toLowerCase();
    return this.adminConfig.customers().filter((c) =>
      !q || c.fullName.toLowerCase().includes(q) || c.email.toLowerCase().includes(q)
    );
  });
}
