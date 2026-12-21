import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-account-profile',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './account-profile.component.html',
})
export class AccountProfileComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);

  readonly form = this.fb.group({
    fullName: [this.auth.currentUser()?.fullName ?? '', Validators.required],
    email: [this.auth.currentUser()?.email ?? '', [Validators.required, Validators.email]],
    phone: [this.auth.currentUser()?.phone ?? '', Validators.required],
  });

  save(): void {
    if (this.form.invalid) return;
    this.auth.updateProfile({
      fullName: this.form.value.fullName!,
      email: this.form.value.email!,
      phone: this.form.value.phone!,
    });
  }
}
