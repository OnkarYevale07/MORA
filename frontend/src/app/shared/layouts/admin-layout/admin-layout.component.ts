import { Component, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import {
  NavigationCancel,
  NavigationEnd,
  NavigationError,
  NavigationStart,
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet,
} from '@angular/router';
import {
  LucideAngularModule,
  LayoutDashboard,
  BarChart3,
  Package,
  FolderTree,
  Award,
  Layers,
  Warehouse,
  ClipboardList,
  ShoppingCart,
  Users,
  Ticket,
  Sparkles,
  MessageSquare,
  RotateCcw,
  Truck,
  Percent,
  LayoutTemplate,
  FileSpreadsheet,
  Shield,
  Settings,
  Menu,
  X,
  ExternalLink,
  Sun,
  Moon,
  LogOut,
} from 'lucide-angular';
import { UserRole } from '../../../core/models/user.model';
import { AuthService } from '../../../core/services/auth.service';
import { ThemeService } from '../../../core/services/theme.service';
import { BrandLoaderComponent } from '../../components/brand-loader/brand-loader.component';

interface NavItem {
  label: string;
  route: string;
  icon: any;
  exact?: boolean;
  roles: UserRole[];
}

interface NavGroup {
  label: string;
  items: NavItem[];
}

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive, LucideAngularModule, BrandLoaderComponent],
  templateUrl: './admin-layout.component.html',
})
export class AdminLayoutComponent {
  readonly auth = inject(AuthService);
  readonly theme = inject(ThemeService);
  private readonly router = inject(Router);
  readonly sidebarOpen = signal(false);
  readonly isModuleLoading = signal(true);

  readonly Menu = Menu;
  readonly X = X;
  readonly ExternalLink = ExternalLink;
  readonly Sun = Sun;
  readonly Moon = Moon;
  readonly LogOut = LogOut;

  readonly roleLabel = computed(() => {
    const r = this.auth.currentUser()?.role ?? 'Admin';
    return r.replace('_', ' ');
  });

  readonly navGroups: NavGroup[] = [
    {
      label: 'Overview',
      items: [
        { label: 'Dashboard', route: '/admin', icon: LayoutDashboard, exact: true, roles: ['Admin', 'CatalogManager', 'Support'] },
        { label: 'Sales Analytics', route: '/admin/analytics', icon: BarChart3, roles: ['Admin'] },
      ],
    },
    {
      label: 'Catalog',
      items: [
        { label: 'Products', route: '/admin/products', icon: Package, roles: ['Admin', 'CatalogManager'] },
        { label: 'Categories', route: '/admin/categories', icon: FolderTree, roles: ['Admin', 'CatalogManager'] },
        { label: 'Brands', route: '/admin/brands', icon: Award, roles: ['Admin', 'CatalogManager'] },
        { label: 'Variants', route: '/admin/variants', icon: Layers, roles: ['Admin', 'CatalogManager'] },
      ],
    },
    {
      label: 'Inventory & Orders',
      items: [
        { label: 'Inventory', route: '/admin/inventory', icon: Warehouse, exact: true, roles: ['Admin', 'CatalogManager'] },
        { label: 'Stock Adjustments', route: '/admin/inventory/adjustments', icon: ClipboardList, roles: ['Admin', 'CatalogManager'] },
        { label: 'Orders', route: '/admin/orders', icon: ShoppingCart, roles: ['Admin', 'Support'] },
        { label: 'Returns & Refunds', route: '/admin/returns', icon: RotateCcw, roles: ['Admin', 'Support'] },
      ],
    },
    {
      label: 'Customers & Growth',
      items: [
        { label: 'Customers', route: '/admin/customers', icon: Users, roles: ['Admin', 'Support'] },
        { label: 'Coupons', route: '/admin/coupons', icon: Ticket, roles: ['Admin'] },
        { label: 'Promotions', route: '/admin/promotions', icon: Sparkles, roles: ['Admin'] },
        { label: 'Reviews Moderation', route: '/admin/reviews', icon: MessageSquare, roles: ['Admin', 'CatalogManager', 'Support'] },
      ],
    },
    {
      label: 'Configuration',
      items: [
        { label: 'Shipping', route: '/admin/shipping', icon: Truck, roles: ['Admin'] },
        { label: 'Tax Rules', route: '/admin/tax', icon: Percent, roles: ['Admin'] },
        { label: 'Homepage Content', route: '/admin/content', icon: LayoutTemplate, roles: ['Admin'] },
        { label: 'Reports & Exports', route: '/admin/reports', icon: FileSpreadsheet, roles: ['Admin'] },
        { label: 'Roles & Permissions', route: '/admin/roles', icon: Shield, roles: ['Admin'] },
        { label: 'Admin Settings', route: '/admin/settings', icon: Settings, roles: ['Admin'] },
      ],
    },
  ];

  readonly visibleNavGroups = computed(() => {
    const role = this.auth.currentUser()?.role ?? 'Guest';
    return this.navGroups
      .map((group) => ({
        ...group,
        items: group.items.filter((item) => item.roles.includes(role)),
      }))
      .filter((group) => group.items.length > 0);
  });

  constructor() {
    setTimeout(() => this.isModuleLoading.set(false), 280);
    this.router.events.pipe(takeUntilDestroyed()).subscribe((ev) => {
      if (ev instanceof NavigationStart && ev.url.startsWith('/admin')) {
        this.isModuleLoading.set(true);
      } else if (
        ev instanceof NavigationEnd ||
        ev instanceof NavigationCancel ||
        ev instanceof NavigationError
      ) {
        setTimeout(() => this.isModuleLoading.set(false), 240);
      }
    });
  }

  signOut(): void {
    this.auth.logout();
    this.router.navigate(['/auth/login']);
  }
}
