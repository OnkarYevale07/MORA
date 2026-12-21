import { Component, inject } from '@angular/core';
import { AdminConfigService } from '../../../../core/services/admin-config.service';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-admin-tax',
  standalone: true,
  imports: [StatusBadgeComponent],
  templateUrl: './admin-tax.component.html',
})
export class AdminTaxComponent {
  readonly adminConfig = inject(AdminConfigService);
}
