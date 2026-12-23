import { HttpClient } from '@angular/common/http';
import { Component, computed, effect, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormsModule } from '@angular/forms';
import { NavigationEnd, Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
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
import { Product } from '../../../core/models/catalog.model';
import { AdminConfigService } from '../../../core/services/admin-config.service';
import { AuthService } from '../../../core/services/auth.service';
import { CartService } from '../../../core/services/cart.service';
import { CatalogService } from '../../../core/services/catalog.service';
import { PolicyModalService } from '../../../core/services/policy-modal.service';
import { ThemeService } from '../../../core/services/theme.service';
import { ToastService } from '../../../core/services/toast.service';
import { WishlistService } from '../../../core/services/wishlist.service';
import { CategoryIconComponent } from '../../components/category-icon/category-icon.component';
import { AiAssistantComponent } from '../../components/ai-assistant/ai-assistant.component';
import { PolicyModalComponent } from '../../components/policy-modal/policy-modal.component';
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
    PolicyModalComponent,
    AiAssistantComponent,
  ],
  templateUrl: './customer-layout.component.html',
})
export class CustomerLayoutComponent {
  readonly catalog = inject(CatalogService);
  readonly cart = inject(CartService);
  readonly wishlist = inject(WishlistService);
  readonly auth = inject(AuthService);
  readonly adminConfig = inject(AdminConfigService);
  readonly policyModal = inject(PolicyModalService);
  readonly theme = inject(ThemeService);
  private readonly toast = inject(ToastService);
  private readonly router = inject(Router);
  private readonly http = inject(HttpClient);

  readonly mobileMenuOpen = signal(false);
  readonly announcementDismissed = signal(false);
  readonly searchDropdownOpen = signal(false);
  readonly pinPopoverOpen = signal(false);
  readonly accountMenuOpen = signal(false);
  readonly moreCategoriesOpen = signal(false);
  readonly deliveryPin = signal('560038');
  readonly deliveryCity = signal('Bengaluru');
  readonly isAuthRoute = signal(this.router.url.startsWith('/auth'));

  readonly visibleNavCategories = computed(() => this.catalog.categories().slice(0, 7));
  readonly overflowNavCategories = computed(() => this.catalog.categories().slice(7));

  constructor() {
    this.catalog.ensureCategoriesLoaded();

    this.router.events
      .pipe(
        filter((e): e is NavigationEnd => e instanceof NavigationEnd),
        takeUntilDestroyed()
      )
      .subscribe((e) => {
        this.isAuthRoute.set(e.urlAfterRedirects.startsWith('/auth'));
      });

    effect((onCleanup) => {
      const q = this.searchQuerySignal().trim();
      if (!q) {
        this.searchSuggestions.set([]);
        return;
      }

      let sub: { unsubscribe(): void } | undefined;
      const timer = setTimeout(() => {
        sub = this.catalog.fetchSuggestions(q, 5).subscribe({
          next: (items) => this.searchSuggestions.set(items),
          error: () => this.searchSuggestions.set([]),
        });
      }, 200);

      onCleanup(() => {
        clearTimeout(timer);
        sub?.unsubscribe();
      });
    });
  }

  pinInput = '560038';
  searchTerm = '';
  readonly searchCategory = signal('');
  readonly searchQuerySignal = signal('');
  readonly searchSuggestions = signal<Product[]>([]);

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
    this.pinPopoverOpen.set(false);

    this.http
      .get<{ pin: string; city: string; area?: string; state?: string }>(`/api/v1/shipping-zones/pincode/${clean}`)
      .subscribe({
        next: (res) => {
          this.deliveryCity.set(res.city);
          this.toast.success('Delivery location updated', `${res.city} (${clean})`);
        },
        error: () => {
          this.deliveryCity.set('India');
          this.toast.info('Delivery PIN updated', `PIN ${clean}`);
        },
      });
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

  goToProduct(id: string): void {
    this.searchDropdownOpen.set(false);
    this.router.navigate(['/products', id]);
  }

  openWishlist(): void {
    if (!this.auth.isAuthenticated()) return;
    this.mobileMenuOpen.set(false);
    this.router.navigate(['/wishlist']);
  }

  openCartPage(): void {
    if (!this.auth.isAuthenticated()) return;
    this.mobileMenuOpen.set(false);
    this.router.navigate(['/cart']);
  }

  signOut(): void {
    this.accountMenuOpen.set(false);
    this.auth.logout();
    this.router.navigate(['/']);
  }
}
