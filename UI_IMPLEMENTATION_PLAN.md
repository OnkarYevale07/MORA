# UI Implementation Plan — MORA E-Commerce Platform

## 1. Repository Audit & Product Decisions

### Current Repository State
- **Workspace**: `c:\Users\Onkar\Desktop\My Work\Ecommerce` is currently empty (greenfield frontend initialization).
- **Toolchain Available**: Node.js `v26.13.1`, npm `11.20.0`, Angular CLI `22.3.0`.
- **Scope**: Frontend-only Angular 20+ (Angular 22) application with clean service abstractions and realistic mock data ready for future ASP.NET Core Web API integration.

### Sensible Product & UX Decisions (Resolving Open Questions)
| Decision Area | Choice for Frontend | Rationale |
|---|---|---|
| **Brand Identity** | **MORA** — Modern Everyday Essentials | Clean, premium, minimal lifestyle & tech-accessories storefront |
| **Store Model** | Single-vendor D2C storefront | Aligns with MVP recommendation in planning doc |
| **Product Categories** | Workspace & Tech, Audio, Carry & Travel, Home & Living, Apparel | Diverse, visual, supports variants (color, size, capacity) |
| **Currency & Locale** | INR (`₹`) with GST-inclusive pricing breakdown | Matches India launch assumption in planning doc |
| **Checkout Flow** | Guest + Authenticated Customer (Demo Mode banner) | Frictionless UX; clearly marked as non-production demo |
| **Payment UI** | Method selection (UPI, Card, NetBanking, COD) — Demo simulation only | Never stores card/UPI credentials; no fake real-transaction claims |
| **Returns & Reviews** | 14-day return window; Verified Purchase badge on reviews | Transparent trust signals without dark patterns |

---

## 2. Application Page Structure & Routes

### Customer Storefront (`CustomerLayoutComponent`)
| Route | Page | Access |
|---|---|---|
| `/` | Home Page | Public |
| `/products` | Product Listing / Catalog Page (with query param filters) | Public |
| `/category/:slug` | Category Page | Public |
| `/search` | Search Results Page | Public |
| `/products/:id` | Product Details Page | Public |
| `/wishlist` | Wishlist Page | Public (persisted in local demo state) |
| `/cart` | Shopping Cart Page | Public |
| `/checkout` | Checkout Page | Public (Guest/Customer) |
| `/order-confirmation/:orderNumber` | Order Confirmation Page | Public |
| `/auth/login` | Login Page | Public |
| `/auth/register` | Registration Page | Public |
| `/auth/forgot-password` | Forgot Password Page | Public |
| `/about` | About Us Page | Public |
| `/contact` | Contact & Support Page | Public |
| `/faq` | FAQ Page | Public |
| `/policies/privacy` | Privacy Policy Page | Public |
| `/policies/terms` | Terms & Conditions Page | Public |
| `/policies/returns` | Return & Refund Policy Page | Public |

### Customer Account (`CustomerLayoutComponent` + Account Sidebar/Tabs)
| Route | Page |
|---|---|
| `/account` | Customer Dashboard Overview |
| `/account/profile` | Profile Management |
| `/account/addresses` | Address Management |
| `/account/orders` | My Orders |
| `/account/orders/:orderNumber` | Order Details |
| `/account/orders/:orderNumber/track` | Order Tracking Timeline |
| `/account/returns` | Return Requests |
| `/account/reviews` | My Reviews & Ratings |
| `/account/settings` | Account Settings & Preferences |

### Admin Operations Console (`AdminLayoutComponent`)
| Route | Page |
|---|---|
| `/admin` | Dashboard Overview (KPIs, charts, low stock, recent orders) |
| `/admin/analytics` | Sales Analytics |
| `/admin/products` | Product Management (list, filter, status, bulk actions) |
| `/admin/products/new` | Add Product |
| `/admin/products/:id/edit` | Edit Product |
| `/admin/categories` | Category Management |
| `/admin/brands` | Brand Management |
| `/admin/variants` | Product Variants Matrix |
| `/admin/inventory` | Inventory Management |
| `/admin/inventory/adjustments` | Stock Adjustments & Audit Log |
| `/admin/orders` | Order Management |
| `/admin/orders/:orderNumber` | Admin Order Details & Fulfillment |
| `/admin/customers` | Customer Management |
| `/admin/coupons` | Coupon Management |
| `/admin/promotions` | Promotion Management |
| `/admin/reviews` | Reviews Moderation |
| `/admin/returns` | Returns & Refunds Management |
| `/admin/shipping` | Shipping Configuration |
| `/admin/tax` | Tax Configuration |
| `/admin/content` | Homepage Content Management |
| `/admin/reports` | Reports & CSV Exports |
| `/admin/roles` | User Roles & Permissions |
| `/admin/settings` | Admin Settings |

---

## 3. Navigation Structure

### Storefront Navigation
- **Top Announcement Bar**: Subtle, dismissible trust/shipping notice (e.g., "Free express delivery on orders above ₹1,999 · 14-day easy returns").
- **Sticky Header**:
  - Left: Brand Logo (`MORA`) + Primary Category Links (Shop All, Workspace, Audio, Carry, Home, Apparel).
  - Center/Expandable: Search bar with debounced live suggestions & recent searches.
  - Right: Account menu (Sign In / My Account / Admin Console link), Wishlist badge, Cart drawer/page trigger with live item count.
- **Mobile Navigation**: Slide-over drawer with category accordion, quick search, account links, and policy links.
- **Footer**: 4-column structured layout (Brand & Newsletter, Shop Categories, Customer Care & Help, Legal & Policies) + payment/trust badges.

### Admin Navigation
- **Collapsible Responsive Sidebar**: Grouped into Overview (Dashboard, Analytics), Catalog (Products, Categories, Brands, Variants), Operations (Inventory, Stock Adjustments, Orders, Returns), Growth (Customers, Coupons, Promotions, Reviews), Configuration (Shipping, Tax, Content, Reports, Roles, Settings).
- **Top Bar**: Breadcrumbs, global quick search, role indicator badge, "View Storefront" link, admin profile menu.

---

## 4. Key User Journeys

1. **Product Discovery & Purchase**: Home → Category/Search → Apply Filters & Sort (synced to URL) → Product Details → Select Variant (Color/Size) & Quantity → Add to Cart → Cart Drawer/Page → Apply Coupon → Checkout (Address + Delivery + Payment Method) → Order Confirmation → Order Tracking.
2. **Wishlist to Cart**: Browse → Heart icon toggles Wishlist → Visit `/wishlist` → Move item to Cart.
3. **Customer Self-Service**: Sign In (Demo Customer) → `/account` → Edit Profile / Add Address → View Order Details → Submit Return Request or Product Review.
4. **Admin Catalog & Fulfillment**: Switch to `/admin` → View KPIs → Create/Edit Product with Variants → Adjust Stock (updates storefront availability immediately) → Filter Orders → Update Fulfillment Status → Moderate Reviews & Process Returns.

---

## 5. Component Architecture

Each component follows the standard multi-file Angular convention (`.component.ts`, `.component.html`, `.component.css` where needed, and `.component.spec.ts`).

```text
src/
  environments/
    environment.ts
    environment.development.ts
  app/
    core/
      data/           # Mock datasets (catalog, orders, admin) separated from services
      guards/         # authGuard, adminGuard
      interceptors/   # Functional HTTP interceptors (apiPrefix, auth, error)
      models/         # Typed domain interfaces (Product, Category, Cart, Order, User, etc.)
      services/       # Signal-based state & API-ready services (Catalog, Cart, Wishlist, Auth, Order, AdminConfig, Theme, Toast)
    shared/
      components/     # ProductCard, SelectDropdown, CategoryIcon, ConfirmDialog, Pagination, Breadcrumbs, EmptyState, LoadingSkeleton, ToastContainer, StarRating, StatusBadge
      layouts/        # CustomerLayout, AdminLayout, AccountLayout, CartDrawer
      pipes/          # InrCurrencyPipe
    features/
      home/
      catalog/        # ProductList & Category browsing
      product-details/
      search/
      cart/
      wishlist/
      checkout/       # Checkout + OrderConfirmation
      authentication/ # Login, Register, ForgotPassword
      static-pages/   # About, Contact, FAQ, PolicyPage
      account/
        account.routes.ts
        orders/       # Orders, OrderDetails, OrderTracking, Returns
      admin/
        admin.routes.ts
        dashboard/    # Dashboard, Analytics
        catalog/      # Products, ProductForm, Categories, Brands, Variants
        inventory/    # Inventory, StockAdjustments
        orders/       # Orders, OrderDetails, Returns
        customers/    # Customers, Reviews
        marketing/    # Coupons, Promotions
        settings/     # Shipping, Tax, Content, Reports, Roles, Settings
    app.config.ts
    app.routes.ts
```

---

## 6. Design System

- **Color Palette**:
  - Background: `#FAF9F6` (Warm Off-White)
  - Surface: `#FFFFFF` (Crisp White)
  - Surface Muted: `#F4F4F5` (Zinc 100)
  - Border: `#E4E4E7` (Zinc 200)
  - Primary Text: `#18181B` (Zinc 900)
  - Secondary Text: `#52525B` (Zinc 600)
  - Muted Text: `#71717A` (Zinc 500)
  - Brand Accent: `#0F766E` (Deep Teal 700, hover `#115E59`)
  - Accent Tint: `#F0FDFA` (Teal 50)
  - Semantic: Success `#15803D`, Warning `#B45309`, Danger `#B91C1C`, Info `#0369A1`
- **Typography**: `Plus Jakarta Sans` (headings & UI) with clean scale (`text-xs` to `text-4xl`), tabular numerals (`tabular-nums`) for prices and tables.
- **Spacing & Radius**: 4px base grid; restrained radii (`rounded-md` 6px for inputs/buttons, `rounded-lg` 8px for cards, `rounded-xl` 12px for modals).
- **Elevation**: Border-first (`1px solid #E4E4E7`), subtle `shadow-sm` only on dropdowns, sticky headers, and modals.
- **States**: Skeleton loaders, clear empty states with recovery actions, accessible `focus-visible` rings, `aria-label`s, and reduced-motion support.

---

## 7. Responsive Behavior

- **Mobile (`360px–430px`)**: Single-column or 2-column compact product grids, slide-over filter drawer, collapsible mobile nav, stacked checkout summary, horizontally scrollable/card-adapted admin tables.
- **Tablet (`768px–1024px`)**: 2–3 column product grids, collapsible admin sidebar overlay, 2-column checkout.
- **Desktop (`1280px–1440px`) & Large (`1600px+`)**: `max-w-7xl` / `max-w-[1440px]` centered container, persistent filter sidebar, 3–4 column product grids, persistent admin sidebar.

---

## 8. Implementation Phases

1. **Phase 1**: Repository audit & `UI_IMPLEMENTATION_PLAN.md` (Current)
2. **Phase 2**: Angular workspace setup, Tailwind CSS, Lucide icons, Design System tokens & shared UI components
3. **Phase 3**: Core models, mock datasets, signal services, Customer & Admin layouts, routing
4. **Phase 4**: Home page & Catalog/Category pages with URL-synced filtering & sorting
5. **Phase 5**: Product Details (gallery, variants, reviews) & Search page
6. **Phase 6**: Wishlist, Cart (drawer & page), Checkout & Order Confirmation
7. **Phase 7**: Authentication & all 9 Customer Account pages + 6 Static/Policy pages
8. **Phase 8**: Admin Layout, Dashboard Overview & Sales Analytics (with interactive SVG charts)
9. **Phase 9**: Admin Product, Category, Brand, Variant, Inventory, Order & Customer Management
10. **Phase 10**: Remaining Admin modules (Coupons, Promotions, Reviews, Returns, Shipping, Tax, Content, Reports, Roles, Settings), responsive polish, and full build/test verification
