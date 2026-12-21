---
name: mora-ecommerce
description: >-
  Project-specific development guide and verification workflow for the MORA Angular e-commerce
  application. Use when adding features, modifying storefront or admin UI, wiring backend APIs,
  styling light/dark theme components, or building and testing this repository.
---

# MORA E-Commerce Development Skill

Follow these project-specific conventions and workflows when working in this repository.

## 1. Architecture & File Placement

Use the vertical feature-slice layout under `src/app/`:

- `src/app/core/models/`: Domain TypeScript interfaces (`product.model.ts`, `order.model.ts`, etc.).
- `src/app/core/services/`: Signal-based state and API/mock services (`AuthService`, `CatalogService`, `CartService`, `OrderService`, `WishlistService`, `AdminConfigService`, `ThemeService`, `ToastService`, `LoadingService`).
- `src/app/core/interceptors/api.interceptor.ts`: Functional HTTP interceptors (`loadingInterceptor`, `apiPrefixInterceptor`, `authInterceptor`, `errorInterceptor`) registered in `src/app/app.config.ts`.
- `src/app/core/guards/auth.guard.ts`: `authGuard` (`/account`) and `adminGuard` (`/admin`).
- `src/app/shared/components/`: Reusable UI primitives (`app-toggle-switch`, `app-select-dropdown`, `app-product-card`, `app-star-rating`, `app-status-badge`, `app-brand-loader`, `app-confirm-dialog`, `app-empty-state`, `app-loading-skeleton`, `app-pagination`, `app-breadcrumbs`, `app-toast-container`, `app-category-icon`).
- `src/app/shared/layouts/`: Separate shells for `customer-layout`, `account-layout`, and `admin-layout`.
- `src/app/features/<feature>/`: Feature-scoped components and lazy-loaded route definitions (`account.routes.ts`, `admin.routes.ts`).

## 2. Component & UI Conventions

- **Separate files**: Always keep `.ts`, `.html`, and `.spec.ts` as separate files for components (avoid inline templates).
- **Standalone & Signals**: Use standalone components with `input()`, `output()`, `signal()`, and `computed()`.
- **Reuse shared controls**:
  - Use `<app-toggle-switch>` for boolean settings/switches (supports `formControlName`, `ngModel`, `size="sm" | "md"`).
  - Use `<app-select-dropdown>` for styled dropdowns.
- **Role-based routing**: Login is unified at `/auth/login`; `authGuard` and `adminGuard` control access to `/account` and `/admin`.
- **No demo artifacts**: Do not add "demo" labels, simulation buttons, or hardcoded credentials in UI templates or storage keys (`mora_cart`, `mora_wishlist`, `mora_theme`, `mora_user_profile`, `mora_recent_searches`, `mora_recently_viewed`).

## 3. Dark Theme Compatibility (`src/styles.css`)

`src/styles.css` defines global dark-mode overrides including:
- `html.dark .bg-white` -> `#18181b !important`
- `html.dark .text-zinc-900` -> `#f4f4f5 !important`

When styling overlay controls, hero cards, or fixed-background elements:
- Do **not** pair `bg-white` with `text-zinc-900` inside dark cards (both invert or collide). Use explicit brand/accent classes (e.g., `bg-teal-600 text-white`) or explicit hex + `dark:` variants (e.g., `bg-white/90 text-[#18181b] dark:bg-zinc-900/90 dark:text-white`).
- Any custom light background like `bg-[#F3EFEA]` must include a `dark:bg-zinc-900` (or similar) counterpart if its children use `text-zinc-900` or `text-zinc-600`.

## 4. API Integration Workflow

1. Configure `useMockData` and `apiBaseUrl` in `src/environments/environment.ts`.
2. Implement `HttpClient` calls inside `src/app/core/services/` while preserving the public Signal API consumed by components.
3. Rely on `api.interceptor.ts` for base URL prefixing, auth headers, global loading state, and error handling.

## 5. Build & Verification

- **Always use `npm run build` / `npm start`** rather than invoking `ng build` directly. `package.json` routes through `scripts/ng-run.mjs`, which sets `NG_BUILD_MAX_WORKERS=1` and `UV_THREADPOOL_SIZE=2` to prevent memory allocation failures on low-RAM environments.
- **Verify changes**:
  1. Run `npm run build` and confirm exit code `0` with zero TypeScript or template errors.
  2. Run `npm test` for Vitest unit tests when modifying services, pipes, or shared components.
