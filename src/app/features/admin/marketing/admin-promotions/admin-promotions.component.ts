import { Component, inject } from '@angular/core';
import { AdminConfigService } from '../../../../core/services/admin-config.service';
import { StatusBadgeComponent } from '../../../../shared/components/status-badge/status-badge.component';

@Component({
  selector: 'app-admin-promotions',
  standalone: true,
  imports: [StatusBadgeComponent],
  templateUrl: './admin-promotions.component.html',
})
export class AdminPromotionsComponent {
  readonly adminConfig = inject(AdminConfigService);
}
