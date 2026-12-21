import { Routes } from '@angular/router';

export const ACCOUNT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./account-dashboard/account-dashboard.component').then((m) => m.AccountDashboardComponent),
  },
  {
    path: 'profile',
    loadComponent: () =>
      import('./account-profile/account-profile.component').then((m) => m.AccountProfileComponent),
  },
  {
    path: 'addresses',
    loadComponent: () =>
      import('./account-addresses/account-addresses.component').then((m) => m.AccountAddressesComponent),
  },
  {
    path: 'orders',
    loadComponent: () =>
      import('./orders/account-orders/account-orders.component').then((m) => m.AccountOrdersComponent),
  },
  {
    path: 'orders/:orderNumber',
    loadComponent: () =>
      import('./orders/account-order-details/account-order-details.component').then(
        (m) => m.AccountOrderDetailsComponent
      ),
  },
  {
    path: 'orders/:orderNumber/track',
    loadComponent: () =>
      import('./orders/account-order-tracking/account-order-tracking.component').then(
        (m) => m.AccountOrderTrackingComponent
      ),
  },
  {
    path: 'returns',
    loadComponent: () =>
      import('./orders/account-returns/account-returns.component').then((m) => m.AccountReturnsComponent),
  },
  {
    path: 'reviews',
    loadComponent: () =>
      import('./account-reviews/account-reviews.component').then((m) => m.AccountReviewsComponent),
  },
  {
    path: 'settings',
    loadComponent: () =>
      import('./account-settings/account-settings.component').then((m) => m.AccountSettingsComponent),
  },
];
