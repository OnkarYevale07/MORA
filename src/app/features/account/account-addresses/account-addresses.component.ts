import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';
import { Address } from '../../../core/models/order.model';
import { ToggleSwitchComponent } from '../../../shared/components/toggle-switch/toggle-switch.component';

@Component({
  selector: 'app-account-addresses',
  standalone: true,
  imports: [ReactiveFormsModule, ToggleSwitchComponent],
  templateUrl: './account-addresses.component.html',
})
export class AccountAddressesComponent {
  readonly auth = inject(AuthService);
  private readonly fb = inject(FormBuilder);
  readonly showForm = signal(false);

  readonly form = this.fb.group({
    label: ['Home', Validators.required],
    fullName: [this.auth.currentUser()?.fullName ?? '', Validators.required],
    phone: [this.auth.currentUser()?.phone ?? '', Validators.required],
    postalCode: ['', Validators.required],
    line1: ['', Validators.required],
    city: ['', Validators.required],
    state: ['', Validators.required],
    isDefault: [false],
  });

  saveAddress(): void {
    if (this.form.invalid) return;
    const v = this.form.value;
    const address: Address = {
      id: `addr-${Date.now()}`,
      label: v.label!,
      fullName: v.fullName!,
      phone: v.phone!,
      line1: v.line1!,
      city: v.city!,
      state: v.state!,
      postalCode: v.postalCode!,
      country: 'India',
      isDefault: Boolean(v.isDefault),
    };
    this.auth.saveAddress(address);
    this.showForm.set(false);
    this.form.reset({ label: 'Home', isDefault: false });
  }
}
