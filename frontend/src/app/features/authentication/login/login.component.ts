import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Eye, EyeOff, LucideAngularModule } from 'lucide-angular';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink, LucideAngularModule],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly submitting = signal(false);
  readonly showPassword = signal(false);
  readonly Eye = Eye;
  readonly EyeOff = EyeOff;

  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
  });

  submit(): void {
    if (this.form.invalid || this.submitting()) return;
    const email = (this.form.value.email ?? '').trim().toLowerCase();
    const password = this.form.value.password ?? '';

    this.submitting.set(true);
    this.auth.loginWithPassword(email, password).subscribe({
      next: (user) => {
        this.submitting.set(false);
        this.router.navigate([user.role === 'customer' ? '/' : '/admin']);
      },
      error: () => {
        this.submitting.set(false);
      },
    });
  }
}
