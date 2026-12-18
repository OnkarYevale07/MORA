import { Component, inject } from '@angular/core';
import { AdminConfigService } from '../../../../core/services/admin-config.service';

@Component({
  selector: 'app-admin-roles',
  standalone: true,
  templateUrl: './admin-roles.component.html',
})
export class AdminRolesComponent {
  readonly adminConfig = inject(AdminConfigService);
}
