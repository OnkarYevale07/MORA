import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ToastService } from '../../../../core/services/toast.service';
import { ToggleSwitchComponent } from '../../../../shared/components/toggle-switch/toggle-switch.component';

@Component({
  selector: 'app-admin-settings',
  standalone: true,
  imports: [FormsModule, ToggleSwitchComponent],
  templateUrl: './admin-settings.component.html',
})
export class AdminSettingsComponent {
  private readonly toast = inject(ToastService);

  storeName = 'MORA Essentials';
  supportEmail = 'support@mora.store';
  returnDays = 14;
  guestCheckout = true;

  save(): void {
    this.toast.success('Admin settings saved');
  }
}
