
# MORA — Modern E-Commerce Frontend (Angular)

**MORA** is a modular, responsive e-commerce storefront and admin operations console built with **Angular 22**, **TypeScript**, **Tailwind CSS v4**, and **Angular Signals**. It is structured using **vertical feature slicing** with a clean separation between UI components, Signal-based state services, HTTP interceptors, and mock data so it can be connected directly to a REST backend (e.g., ASP.NET Core, Node.js, or Spring Boot).


---


## Table of Contents


- [Tech Stack](#tech-stack)
- [Features Overview](#features-overview)
- [Project Structure](#project-structure)
- [Prerequisites & Getting Started](#prerequisites--getting-started)
- [Available Scripts](#available-scripts)
- [Application Routes](#application-routes)
- [Architecture & API Integration Guide](#architecture--api-integration-guide)
- [Local Storage Keys](#local-storage-keys)
- [Development Conventions](#development-conventions)

---


## Tech Stack


| Layer      | Technology                                                             |
| ---------- | ---------------------------------------------------------------------- |
| Framework  | Angular `^22.3.0` (Standalone Components, Lazy-Loaded Routes, Signals) |
| Language   | TypeScript `~6.0.2`                                                    |
| Styling    | Tailwind CSS `^4.3.5` (`@tailwindcss/postcss`) + Dark/Light Theme      |
| Icons      | `lucide-angular` `^1.0.0`                                              |
| Utilities  | `@angular/cdk` `^22.3.4`, `rxjs` `~7.8.0`                              |
| Testing    | Vitest `^5.1.2` (`jsdom` `^31.3.0`)                                    |
| Formatting | Prettier `^3.8.1`                                                      |


---


## Features Overview


### 1. Customer Storefront

- **Home Page**: Multi-layout hero carousel (uniform sizing across distinct slide layouts), category showcase, featured products, and brand intro loader.
- **Catalog & Filtering (`/products`, `/category/:slug`)**: Category, brand, price ceiling, rating, and availability filters, sorting dropdown, and pagination.
- **Search (`/search`)**: Live search bar with recent searches and results filtering.
- **Product Details (`/products/:id`)**: Vertical thumbnail gallery with multiple images per variant, hover-to-zoom viewer, color/size variant selection, stock status, and customer reviews with star ratings.
- **Wishlist (`/wishlist`) & Cart (`/cart`)**: Slide-out cart drawer (`app-cart-drawer`), persistent wishlist and cart counts, quantity controls, and subtotal calculations.
- **Checkout & Order Confirmation (`/checkout`, `/order-confirmation/:orderNumber`)**: Address selection/entry, coupon validation, terms consent guard, and animated order confirmation.
- **Theme Support**: Global Light and Dark mode toggle (`ThemeService`).


### 2. Customer Account (`/account`)

Protected by `authGuard`:

- Dashboard overview, profile editing, and shipping address management (`default` toggle).
- Order history, detailed order breakdown, step-by-step animated order tracking (`/account/orders/:orderNumber/track`), return requests, reviews, and notification preferences.


### 3. Admin Operations Console (`/admin`)

Protected by `adminGuard` with role-based access and a dedicated responsive sidebar layout:

- **Analytics**: Dashboard overview and sales analytics.
- **Catalog & Inventory**: Products CRUD, multi-image variant upload form, categories, brands, variants, inventory overview, and stock adjustments.
- **Orders & Customers**: Order management, order details, returns/refunds, customer directory, and review moderation.
- **Marketing & Configuration**: Coupons, promotions, shipping rules, tax configuration, live homepage content editor, CSV/Excel report exports, user roles & permissions, and store settings.

---

## Project Structure

The codebase follows a **feature-wise (vertical slice)** architecture under `src/app/`:

```text
src/
├── environments/
│   └── environment.ts               # Environment flags (production, useMockData, apiBaseUrl)
├── styles.css                       # Tailwind v4 entry + global dark theme & utility styles
└── app/
    ├── app.config.ts                # HttpClient interceptors & router configuration
    ├── app.routes.ts                # Top-level lazy routes (Storefront, Account, Admin)
    ├── core/
    │   ├── data/                    # Mock datasets (products, categories, orders, admin)
    │   ├── guards/                  # authGuard & adminGuard
    │   ├── interceptors/            # loading, apiPrefix, auth, error HTTP interceptors
    │   ├── models/                  # TypeScript interfaces (product, order, user, admin)
    │   └── services/                # Signal-based state & domain services
    │       ├── admin-config.service.ts
    │       ├── auth.service.ts
    │       ├── cart.service.ts
    │       ├── catalog.service.ts
    │       ├── loading.service.ts
    │       ├── order.service.ts
    │       ├── theme.service.ts
    │       ├── toast.service.ts
    │       └── wishlist.service.ts
    ├── shared/
    │   ├── components/              # Reusable UI primitives (brand-loader, product-card,
    │   │                            # select-dropdown, toggle-switch, star-rating, etc.)
    │   ├── layouts/                 # customer-layout, account-layout, admin-layout
    │   └── pipes/                   # inr-currency pipe
    └── features/
        ├── home/                    # Storefront landing page & carousel
        ├── catalog/                 # Product listing & filters
        ├── product-details/         # Product gallery, zoom, variants, reviews
        ├── search/                  # Search results page
        ├── wishlist/                # Saved items page
        ├── cart/                    # Shopping bag page & drawer
        ├── checkout/                # Checkout form & order confirmation
        ├── authentication/          # Login, register, forgot password
        ├── static-pages/            # About, contact, FAQ, privacy, terms, returns policies
        ├── account/                 # Customer account feature module & routes
        └── admin/                   # Admin console feature module & routes
````

---


## Prerequisites & Getting Started


### Prerequisites

- **Node.js**: v20+ recommended
- **npm**: v10+ (`packageManager` is set to `npm@11.20.0`)


### Installation


1. **Clone the repository**
   ```bash
   git clone https://github.com/OnkarYevale07/MORA.git
   cd MORA
   ```


```bash
npm install
```

3. **Start the development server**
   ```bash
   npm start
````

Open [http://localhost:4200/](http://localhost:4200/) in your browser. The app reloads automatically on file changes.

---

## Available Scripts

All `start`, `build`, and `watch` scripts run through `scripts/ng-run.mjs`, which sets `NG_BUILD_MAX_WORKERS=1` and `UV_THREADPOOL_SIZE=2` to prevent worker memory exhaustion on constrained machines:

| Command                | Description                                                                |
| ---------------------- | -------------------------------------------------------------------------- |
| `npm start`            | Runs `ng serve` with memory-safe worker limits at `http://localhost:4200/` |
| `npm run build`        | Builds the production bundle into `dist/mora-ecommerce`                    |
| `npm run watch`        | Runs an incremental development build in watch mode                        |
| `npm test`             | Runs unit tests with Vitest (`ng test`)                                    |
| `npm run ng -- <args>` | Runs Angular CLI commands directly                                         |

---

## Application Routes

### Public Storefront & Auth

| Path                                                        | Description                       |
| ----------------------------------------------------------- | --------------------------------- |
| `/`                                                         | Home page                         |
| `/products`                                                 | All products catalog              |
| `/category/:slug`                                           | Category-filtered product listing |
| `/products/:id`                                             | Product details page              |
| `/search`                                                   | Search results page               |
| `/wishlist`                                                 | Wishlist page                     |
| `/cart`                                                     | Shopping cart page                |
| `/checkout`                                                 | Checkout page                     |
| `/order-confirmation/:orderNumber`                          | Order confirmation page           |
| `/auth/login`                                               | Role-aware login page             |
| `/auth/register`                                            | Customer registration page        |
| `/auth/forgot-password`                                     | Password reset request page       |
| `/about`, `/contact`, `/faq`                                | Informational pages               |
| `/policies/privacy`, `/policies/terms`, `/policies/returns` | Legal & policy pages              |

### Customer Account (`/account`, requires `authGuard`)

- `/account` — Account dashboard
- `/account/profile` — Profile management
- `/account/addresses` — Saved shipping addresses
- `/account/orders` — Order history
- `/account/orders/:orderNumber` — Order details
- `/account/orders/:orderNumber/track` — Order tracking timeline
- `/account/returns` — Return requests
- `/account/reviews` — My reviews & ratings
- `/account/settings` — Notification & account settings

### Admin Console (`/admin`, requires `adminGuard`)

- `/admin` — Admin dashboard overview
- `/admin/analytics` — Sales analytics
- `/admin/products`, `/admin/products/new`, `/admin/products/:id/edit` — Product management
- `/admin/categories`, `/admin/brands`, `/admin/variants` — Taxonomy & variants
- `/admin/inventory`, `/admin/inventory/adjustments` — Inventory & stock adjustments
- `/admin/orders`, `/admin/orders/:orderNumber`, `/admin/returns` — Order fulfillment & returns
- `/admin/customers`, `/admin/reviews` — Customer directory & review moderation
- `/admin/coupons`, `/admin/promotions` — Discounts & campaigns
- `/admin/shipping`, `/admin/tax`, `/admin/content` — Storefront & checkout configuration
- `/admin/reports`, `/admin/roles`, `/admin/settings` — Exports, RBAC, and system settings

---

## Architecture & API Integration Guide

### Environment Configuration

`src/environments/environment.ts` controls API routing and mock mode:

```ts
export const environment = {
  production: true,
  useMockData: true,
  apiBaseUrl: '/api/v1',
};
```


### HTTP Interceptors

Registered globally in `src/app/app.config.ts` (`src/app/core/interceptors/api.interceptor.ts`):

1. `loadingInterceptor` — Tracks active HTTP requests via `LoadingService`.
2. `apiPrefixInterceptor` — Prepends `environment.apiBaseUrl` to relative API requests.
3. `authInterceptor` — Attaches authorization headers when authenticated.
4. `errorInterceptor` — Centralizes HTTP error handling and user notifications.


### Connecting a Real Backend

1. Update `apiBaseUrl` (and `useMockData: false`) in `src/environments/environment.ts`.
2. Replace mock dataset reads/mutations inside `src/app/core/services/` (`AuthService`, `CatalogService`, `CartService`, `OrderService`, `AdminConfigService`, `WishlistService`) with `HttpClient` calls targeting your backend endpoints.
3. Because components read from Signals exposed by these services, UI templates and feature components do not need to be rewritten.

---

## Local Storage Keys

Non-sensitive client state is persisted under:

- `mora_user_profile` — Active user session profile (if signed in)
- `mora_cart` — Shopping bag items
- `mora_wishlist` — Saved product IDs
- `mora_theme` — Selected theme (`light` / `dark`)
- `mora_recent_searches` — Recent search terms
- `mora_recently_viewed` — Recently viewed product IDs

---

## Development Conventions

- **Standalone Components**: All components are standalone; keep `.ts`, `.html`, and `.spec.ts` in separate files.
- **State Management**: Prefer Angular `signal()` and `computed()` inside `core/services/`.
- **Forms**: Use `ReactiveFormsModule` for multi-field forms and `ControlValueAccessor` for reusable form controls (e.g., `app-toggle-switch`).
- **Lazy Loading**: All feature pages and sub-routes are lazy-loaded via `loadComponent` / `loadChildren`.
