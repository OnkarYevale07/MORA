import { Component, inject } from '@angular/core';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import {
  LucideAngularModule,
  LayoutDashboard,
  User,
  MapPin,
  Package,
  RotateCcw,
  Star,
  Settings,
  LogOut,
} from 'lucide-angular';
import { AuthService } from '../../../core/services/auth.service';

@Component({
  selector: 'app-account-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, LucideAngularModule],
  templateUrl: './account-layout.component.html',
})
export class AccountLayoutComponent {
  readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  readonly LogOut = LogOut;

  readonly navItems = [
    { label: 'Dashboard', route: '/account', icon: LayoutDashboard, exact: true },
    { label: 'Profile', route: '/account/profile', icon: User },
    { label: 'Addresses', route: '/account/addresses', icon: MapPin },
    { label: 'My Orders', route: '/account/orders', icon: Package },
    { label: 'Return Requests', route: '/account/returns', icon: RotateCcw },
    { label: 'My Reviews', route: '/account/reviews', icon: Star },
    { label: 'Account Settings', route: '/account/settings', icon: Settings },
  ];

  signOut(): void {
    this.auth.logout();
    this.router.navigate(['/']);
  }
}
