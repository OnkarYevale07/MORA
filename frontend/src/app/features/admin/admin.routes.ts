import { Routes } from '@angular/router';

export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./dashboard/admin-dashboard/admin-dashboard.component').then((m) => m.AdminDashboardComponent),
  },
  {
    path: 'analytics',
    loadComponent: () =>
      import('./dashboard/admin-analytics/admin-analytics.component').then((m) => m.AdminAnalyticsComponent),
  },
  {
    path: 'products',
    loadComponent: () =>
      import('./catalog/admin-products/admin-products.component').then((m) => m.AdminProductsComponent),
  },
  {
    path: 'products/new',
    loadComponent: () =>
      import('./catalog/admin-product-form/admin-product-form.component').then((m) => m.AdminProductFormComponent),
  },
  {
    path: 'products/:id/edit',
    loadComponent: () =>
      import('./catalog/admin-product-form/admin-product-form.component').then((m) => m.AdminProductFormComponent),
  },
  {
    path: 'categories',
    loadComponent: () =>
      import('./catalog/admin-categories/admin-categories.component').then((m) => m.AdminCategoriesComponent),
  },
  {
    path: 'brands',
    loadComponent: () =>
      import('./catalog/admin-brands/admin-brands.component').then((m) => m.AdminBrandsComponent),
  },
  {
    path: 'variants',
    loadComponent: () =>
      import('./catalog/admin-variants/admin-variants.component').then((m) => m.AdminVariantsComponent),
  },
  {
    path: 'inventory',
    loadComponent: () =>
      import('./inventory/admin-inventory/admin-inventory.component').then((m) => m.AdminInventoryComponent),
  },
  {
    path: 'inventory/adjustments',
    loadComponent: () =>
      import('./inventory/admin-stock-adjustments/admin-stock-adjustments.component').then(
        (m) => m.AdminStockAdjustmentsComponent
      ),
  },
  {
    path: 'orders',
    loadComponent: () =>
      import('./orders/admin-orders/admin-orders.component').then((m) => m.AdminOrdersComponent),
  },
  {
    path: 'orders/:orderNumber',
    loadComponent: () =>
      import('./orders/admin-order-details/admin-order-details.component').then((m) => m.AdminOrderDetailsComponent),
  },
  {
    path: 'returns',
    loadComponent: () =>
      import('./orders/admin-returns/admin-returns.component').then((m) => m.AdminReturnsComponent),
  },
  {
    path: 'customers',
    loadComponent: () =>
      import('./customers/admin-customers/admin-customers.component').then((m) => m.AdminCustomersComponent),
  },
  {
    path: 'reviews',
    loadComponent: () =>
      import('./customers/admin-reviews/admin-reviews.component').then((m) => m.AdminReviewsComponent),
  },
  {
    path: 'coupons',
    loadComponent: () =>
      import('./marketing/admin-coupons/admin-coupons.component').then((m) => m.AdminCouponsComponent),
  },
  {
    path: 'promotions',
    loadComponent: () =>
      import('./marketing/admin-promotions/admin-promotions.component').then((m) => m.AdminPromotionsComponent),
  },
  {
    path: 'shipping',
    loadComponent: () =>
      import('./settings/admin-shipping/admin-shipping.component').then((m) => m.AdminShippingComponent),
  },
  {
    path: 'tax',
    loadComponent: () =>
      import('./settings/admin-tax/admin-tax.component').then((m) => m.AdminTaxComponent),
  },
  {
    path: 'content',
    loadComponent: () =>
      import('./settings/admin-content/admin-content.component').then((m) => m.AdminContentComponent),
  },
  {
    path: 'reports',
    loadComponent: () =>
      import('./settings/admin-reports/admin-reports.component').then((m) => m.AdminReportsComponent),
  },
  {
    path: 'roles',
    loadComponent: () =>
      import('./settings/admin-roles/admin-roles.component').then((m) => m.AdminRolesComponent),
  },
  {
    path: 'settings',
    loadComponent: () =>
      import('./settings/admin-settings/admin-settings.component').then((m) => m.AdminSettingsComponent),
  },
];
