import { Component, inject } from '@angular/core';
import { AdminConfigService } from '../../../../core/services/admin-config.service';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';
import { InrCurrencyPipe } from '../../../../shared/pipes/inr-currency.pipe';

@Component({
  selector: 'app-admin-shipping',
  standalone: true,
  imports: [StatusBadgeComponent, InrCurrencyPipe],
  templateUrl: './admin-shipping.component.html',
})
export class AdminShippingComponent {
  readonly adminConfig = inject(AdminConfigService);
}
