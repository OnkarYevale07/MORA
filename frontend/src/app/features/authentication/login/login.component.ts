import { Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { UserRole } from '../../../core/models/user.model';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  private readonly fb = inject(FormBuilder);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  readonly form = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(6)]],
  });

  submit(): void {
    if (this.form.invalid) return;
    const email = (this.form.value.email ?? '').trim().toLowerCase();
    let role: Exclude<UserRole, 'guest'> = 'customer';
    if (email.startsWith('admin@')) role = 'admin';
    else if (email.startsWith('catalog@')) role = 'catalog_manager';
    else if (email.startsWith('support@')) role = 'support';

    this.auth.login(role, email);
    this.router.navigate([role === 'customer' ? '/account' : '/admin']);
  }
}
