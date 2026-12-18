import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AdminConfigService } from '../../../core/services/admin-config.service';

@Component({
  selector: 'app-contact',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './contact.component.html',
})
export class ContactComponent {
  private readonly fb = inject(FormBuilder);
  private readonly adminConfig = inject(AdminConfigService);
  readonly submitted = signal(false);

  readonly form = this.fb.group({
    name: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    orderNumber: [''],
    subject: ['', Validators.required],
    message: ['', Validators.required],
  });

  submit(): void {
    if (this.form.invalid) return;
    const v = this.form.value;
    this.adminConfig.submitSupportTicket({
      name: v.name!,
      email: v.email!,
      orderNumber: v.orderNumber || undefined,
      subject: v.subject!,
      message: v.message!,
    });
    this.submitted.set(true);
  }
}
