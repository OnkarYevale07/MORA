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
    const r = this.auth.currentUser()?.role ?? 'admin';
    return r.replace('_', ' ');
  });

  readonly navGroups: NavGroup[] = [
    {
      label: 'Overview',
      items: [
        { label: 'Dashboard', route: '/admin', icon: LayoutDashboard, exact: true, roles: ['admin', 'catalog_manager', 'support'] },
        { label: 'Sales Analytics', route: '/admin/analytics', icon: BarChart3, roles: ['admin'] },
      ],
    },
    {
      label: 'Catalog',
      items: [
        { label: 'Products', route: '/admin/products', icon: Package, roles: ['admin', 'catalog_manager'] },
        { label: 'Categories', route: '/admin/categories', icon: FolderTree, roles: ['admin', 'catalog_manager'] },
        { label: 'Brands', route: '/admin/brands', icon: Award, roles: ['admin', 'catalog_manager'] },
        { label: 'Variants', route: '/admin/variants', icon: Layers, roles: ['admin', 'catalog_manager'] },
      ],
    },
    {
      label: 'Inventory & Orders',
      items: [
        { label: 'Inventory', route: '/admin/inventory', icon: Warehouse, exact: true, roles: ['admin', 'catalog_manager'] },
        { label: 'Stock Adjustments', route: '/admin/inventory/adjustments', icon: ClipboardList, roles: ['admin', 'catalog_manager'] },
        { label: 'Orders', route: '/admin/orders', icon: ShoppingCart, roles: ['admin', 'support'] },
        { label: 'Returns & Refunds', route: '/admin/returns', icon: RotateCcw, roles: ['admin', 'support'] },
      ],
    },
    {
      label: 'Customers & Growth',
      items: [
        { label: 'Customers', route: '/admin/customers', icon: Users, roles: ['admin', 'support'] },
        { label: 'Coupons', route: '/admin/coupons', icon: Ticket, roles: ['admin'] },
        { label: 'Promotions', route: '/admin/promotions', icon: Sparkles, roles: ['admin'] },
        { label: 'Reviews Moderation', route: '/admin/reviews', icon: MessageSquare, roles: ['admin', 'catalog_manager', 'support'] },
      ],
    },
    {
      label: 'Configuration',
      items: [
        { label: 'Shipping', route: '/admin/shipping', icon: Truck, roles: ['admin'] },
        { label: 'Tax Rules', route: '/admin/tax', icon: Percent, roles: ['admin'] },
        { label: 'Homepage Content', route: '/admin/content', icon: LayoutTemplate, roles: ['admin'] },
        { label: 'Reports & Exports', route: '/admin/reports', icon: FileSpreadsheet, roles: ['admin'] },
        { label: 'Roles & Permissions', route: '/admin/roles', icon: Shield, roles: ['admin'] },
        { label: 'Admin Settings', route: '/admin/settings', icon: Settings, roles: ['admin'] },
      ],
    },
  ];

  readonly visibleNavGroups = computed(() => {
    const role = this.auth.currentUser()?.role ?? 'guest';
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
