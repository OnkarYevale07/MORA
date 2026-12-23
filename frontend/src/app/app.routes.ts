import { Routes } from '@angular/router';
import { adminGuard, authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  // Customer Storefront
  {
    path: '',
    loadComponent: () =>
      import('./shared/layouts/customer-layout/customer-layout.component').then((m) => m.CustomerLayoutComponent),
    children: [
      {
        path: '',
        loadComponent: () => import('./features/home/home.component').then((m) => m.HomeComponent),
      },
      {
        path: 'products',
        loadComponent: () =>
          import('./features/catalog/product-list/product-list.component').then((m) => m.ProductListComponent),
      },
      {
        path: 'category/:slug',
        loadComponent: () =>
          import('./features/catalog/product-list/product-list.component').then((m) => m.ProductListComponent),
      },
      {
        path: 'products/:id',
        loadComponent: () =>
          import('./features/product-details/product-details.component').then(
            (m) => m.ProductDetailsComponent
          ),
      },
      {
        path: 'search',
        loadComponent: () =>
          import('./features/search/search.component').then((m) => m.SearchComponent),
      },
      {
        path: 'wishlist',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/wishlist/wishlist.component').then((m) => m.WishlistComponent),
      },
      {
        path: 'cart',
        canActivate: [authGuard],
        loadComponent: () => import('./features/cart/cart.component').then((m) => m.CartComponent),
      },
      {
        path: 'checkout',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/checkout/checkout.component').then((m) => m.CheckoutComponent),
      },
      {
        path: 'order-confirmation/:orderNumber',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./features/checkout/order-confirmation/order-confirmation.component').then(
            (m) => m.OrderConfirmationComponent
          ),
      },

      // Authentication
      {
        path: 'auth/login',
        loadComponent: () =>
          import('./features/authentication/login/login.component').then((m) => m.LoginComponent),
      },
      {
        path: 'auth/register',
        loadComponent: () =>
          import('./features/authentication/register/register.component').then((m) => m.RegisterComponent),
      },
      {
        path: 'auth/forgot-password',
        loadComponent: () =>
          import('./features/authentication/forgot-password/forgot-password.component').then(
            (m) => m.ForgotPasswordComponent
          ),
      },

      // Static & Policy Pages
      {
        path: 'about',
        loadComponent: () =>
          import('./features/static-pages/about/about.component').then((m) => m.AboutComponent),
      },
      {
        path: 'contact',
        loadComponent: () =>
          import('./features/static-pages/contact/contact.component').then((m) => m.ContactComponent),
      },
      {
        path: 'faq',
        loadComponent: () =>
          import('./features/static-pages/faq/faq.component').then((m) => m.FaqComponent),
      },
      {
        path: 'policies/privacy',
        data: { policyType: 'privacy' },
        loadComponent: () =>
          import('./features/static-pages/policy-page/policy-page.component').then(
            (m) => m.PolicyPageComponent
          ),
      },
      {
        path: 'policies/terms',
        data: { policyType: 'terms' },
        loadComponent: () =>
          import('./features/static-pages/policy-page/policy-page.component').then(
            (m) => m.PolicyPageComponent
          ),
      },
      {
        path: 'policies/returns',
        data: { policyType: 'returns' },
        loadComponent: () =>
          import('./features/static-pages/policy-page/policy-page.component').then(
            (m) => m.PolicyPageComponent
          ),
      },

      // Customer Account (Feature Routes)
      {
        path: 'account',
        canActivate: [authGuard],
        loadComponent: () =>
          import('./shared/layouts/account-layout/account-layout.component').then((m) => m.AccountLayoutComponent),
        loadChildren: () =>
          import('./features/account/account.routes').then((m) => m.ACCOUNT_ROUTES),
      },
    ],
  },

  // Admin Operations Console (Feature Routes)
  {
    path: 'admin',
    canActivate: [adminGuard],
    loadComponent: () =>
      import('./shared/layouts/admin-layout/admin-layout.component').then((m) => m.AdminLayoutComponent),
    loadChildren: () => import('./features/admin/admin.routes').then((m) => m.ADMIN_ROUTES),
  },

  { path: '**', redirectTo: '' },
];
