import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import {
  LucideAngularModule,
  Search,
  Heart,
  ShoppingBag,
  User,
  Menu,
  X,
  ShieldCheck,
  Clock,
  ArrowUpRight,
  MapPin,
  LayoutGrid,
  Package,
  HelpCircle,
  ChevronDown,
  Sun,
  Moon,
  LogOut,
} from 'lucide-angular';
import { AdminConfigService } from '../../../core/services/admin-config.service';
import { AuthService } from '../../../core/services/auth.service';
import { CartService } from '../../../core/services/cart.service';
import { CatalogService } from '../../../core/services/catalog.service';
import { ThemeService } from '../../../core/services/theme.service';
import { ToastService } from '../../../core/services/toast.service';
import { WishlistService } from '../../../core/services/wishlist.service';
import { CategoryIconComponent } from '../../components/category-icon/category-icon.component';
import { InrCurrencyPipe } from '../../pipes/inr-currency.pipe';
import { CartDrawerComponent } from '../cart-drawer/cart-drawer.component';

@Component({
  selector: 'app-customer-layout',
  standalone: true,
  imports: [
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    FormsModule,
    LucideAngularModule,
    InrCurrencyPipe,
    CartDrawerComponent,
    CategoryIconComponent,
  ],
  templateUrl: './customer-layout.component.html',
})
export class CustomerLayoutComponent {
  readonly catalog = inject(CatalogService);
  readonly cart = inject(CartService);
  readonly wishlist = inject(WishlistService);
  readonly auth = inject(AuthService);
  readonly adminConfig = inject(AdminConfigService);
  readonly theme = inject(ThemeService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);

  readonly mobileMenuOpen = signal(false);
  readonly announcementDismissed = signal(false);
  readonly searchDropdownOpen = signal(false);
  readonly pinPopoverOpen = signal(false);
  readonly accountMenuOpen = signal(false);
  readonly deliveryPin = signal('560038');
  readonly deliveryCity = signal('Bengaluru');

  pinInput = '560038';
  searchTerm = '';
  readonly searchCategory = signal('');
  readonly searchQuerySignal = signal('');
  readonly searchSuggestions = computed(() =>
    this.catalog.getSuggestions(this.searchQuerySignal(), 5)
  );

  readonly Search = Search;
  readonly Heart = Heart;
  readonly ShoppingBag = ShoppingBag;
  readonly User = User;
  readonly Menu = Menu;
  readonly X = X;
  readonly ShieldCheck = ShieldCheck;
  readonly Clock = Clock;
  readonly ArrowUpRight = ArrowUpRight;
  readonly MapPin = MapPin;
  readonly LayoutGrid = LayoutGrid;
  readonly Package = Package;
  readonly HelpCircle = HelpCircle;
  readonly ChevronDown = ChevronDown;
  readonly Sun = Sun;
  readonly Moon = Moon;
  readonly LogOut = LogOut;

  applyPin(): void {
    const clean = this.pinInput.trim();
    if (!/^\d{6}$/.test(clean)) {
      this.toast.error('Invalid PIN code', 'Please enter a 6-digit Indian PIN code.');
      return;
    }
    this.deliveryPin.set(clean);
    const cityMap: Record<string, string> = {
      '56': 'Bengaluru',
      '40': 'Mumbai',
      '11': 'New Delhi',
      '60': 'Chennai',
      '50': 'Hyderabad',
    };
    this.deliveryCity.set(cityMap[clean.slice(0, 2)] ?? 'India');
    this.pinPopoverOpen.set(false);
    this.toast.success('Delivery location updated', `${this.deliveryCity()} (${clean})`);
  }

  onSearchInput(): void {
    this.searchQuerySignal.set(this.searchTerm);
    this.searchDropdownOpen.set(true);
  }

  submitSearch(): void {
    const q = this.searchTerm.trim();
    this.searchDropdownOpen.set(false);
    if (this.searchCategory() && !q) {
      this.router.navigate(['/category', this.searchCategory()]);
      return;
    }
    if (q) {
      this.catalog.recordSearch(q);
      this.router.navigate(['/search'], { queryParams: { q } });
    } else {
      this.router.navigate(['/products']);
    }
  }

  selectSearchTerm(term: string): void {
    this.searchTerm = term;
    this.searchQuerySignal.set(term);
    this.submitSearch();
  }

  goToProduct(slug: string): void {
    this.searchDropdownOpen.set(false);
    this.router.navigate(['/products', slug]);
  }

  signOut(): void {
    this.accountMenuOpen.set(false);
    this.auth.logout();
    this.router.navigate(['/']);
  }
}
