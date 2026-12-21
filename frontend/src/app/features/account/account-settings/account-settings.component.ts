import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { ToastService } from '../../../core/services/toast.service';
import { ToggleSwitchComponent } from '../../../shared/components/toggle-switch/toggle-switch.component';

@Component({
  selector: 'app-account-settings',
  standalone: true,
  imports: [FormsModule, ToggleSwitchComponent],
  templateUrl: './account-settings.component.html',
})
export class AccountSettingsComponent {
  readonly auth = inject(AuthService);
  readonly toast = inject(ToastService);
}
