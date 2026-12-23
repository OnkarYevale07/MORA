import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, catchError, firstValueFrom, map, of, tap } from 'rxjs';
import { Address } from '../models/order.model';
import { User, UserRole } from '../models/user.model';
import { ToastService } from './toast.service';
import { TokenStorageService } from './token-storage.service';

interface AuthResponsePayload {
  accessToken: string;
  expiresAtUtc: string;
  user: User;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly toast = inject(ToastService);
  private readonly tokenStorage = inject(TokenStorageService);
  private readonly authChannel =
    typeof BroadcastChannel !== 'undefined' ? new BroadcastChannel('mora_auth_sync') : null;

  private readonly _currentUser = signal<User | null>(null);
  private readonly _addresses = signal<Address[]>([]);

  readonly currentUser = this._currentUser.asReadonly();
  readonly isAuthenticated = computed(() => this._currentUser() !== null);
  readonly isAdmin = computed(() => {
    const role = this._currentUser()?.role;
    return role === 'admin' || role === 'catalog_manager' || role === 'support';
  });
  readonly addresses = this._addresses.asReadonly();

  constructor() {
    if (this.authChannel) {
      this.authChannel.onmessage = (event: MessageEvent<{ type?: string }>) => {
        if (event.data?.type === 'login') {
          this.restoreSession();
        } else if (event.data?.type === 'logout') {
          this.clearSession();
          if (this.router.url.startsWith('/account') || this.router.url.startsWith('/admin')) {
            this.router.navigate(['/auth/login']);
          }
        }
      };
    }
  }

  restoreSession(): Promise<void> {
    return firstValueFrom(
      this.http
        .get<User>('/api/v1/auth/me', {
          headers: new HttpHeaders({ 'X-Silent-Auth-Check': 'true' }),
        })
        .pipe(
          tap((user) => {
            const normalized = this.normalizeUser(user);
            this._currentUser.set(normalized);
            this.loadAddresses();
          }),
          catchError(() => {
            this.clearSession();
            return of(null);
          }),
          map(() => void 0)
        )
    );
  }

  refreshSession(): void {
    this.http.get<User>('/api/v1/auth/me').subscribe({
      next: (user) => {
        const normalized = this.normalizeUser(user);
        this._currentUser.set(normalized);
        this.loadAddresses();
      },
      error: () => {
        this.clearSession();
      },
    });
  }

  clearSession(): void {
    this._currentUser.set(null);
    this._addresses.set([]);
    this.tokenStorage.clear();
  }

  loginWithPassword(email: string, password: string): Observable<User> {
    return this.http
      .post<AuthResponsePayload>('/api/v1/auth/login', { email, password })
      .pipe(
        tap((res) => this.handleAuthSuccess(res, `Welcome back, ${res.user.fullName}`)),
        map((res) => this.normalizeUser(res.user))
      );
  }

  registerAccount(fullName: string, email: string, phone: string, password: string): Observable<User> {
    return this.http
      .post<AuthResponsePayload>('/api/v1/auth/register', { fullName, email, phone, password })
      .pipe(
        tap((res) => this.handleAuthSuccess(res, `Welcome to MORA, ${fullName}`)),
        map((res) => this.normalizeUser(res.user))
      );
  }

  forgotPassword(email: string): Observable<{ message: string }> {
    return this.http.post<{ message: string }>('/api/v1/auth/forgot-password', { email });
  }

  /**
   * Backwards-compatible helper for any demo/test callers.
   */
  login(role: Exclude<UserRole, 'guest'> = 'customer', email?: string): void {
    const defaultCreds: Record<Exclude<UserRole, 'guest'>, { email: string; password: string }> = {
      admin: { email: 'admin@mora.store', password: 'Admin@123' },
      catalog_manager: { email: 'catalog@mora.store', password: 'Catalog@123' },
      support: { email: 'support@mora.store', password: 'Support@123' },
      customer: { email: 'aarav.mehta@example.com', password: 'Customer@123' },
    };
    const creds = defaultCreds[role];
    this.loginWithPassword(email || creds.email, creds.password).subscribe();
  }

  register(fullName: string, email: string, phone: string, password = 'Password123!'): void {
    this.registerAccount(fullName, email, phone, password).subscribe();
  }

  logout(): void {
    this.http.post('/api/v1/auth/logout', {}).subscribe({
      error: () => {
        // Ignore network errors on logout
      },
    });
    this.clearSession();
    this.authChannel?.postMessage({ type: 'logout' });
    this.toast.info('Signed out');
  }

  updateProfile(patch: Partial<Pick<User, 'fullName' | 'email' | 'phone' | 'newsletterOptIn' | 'orderSmsAlerts'>>): void {
    this.http.put<User>('/api/v1/auth/me', patch).subscribe({
      next: (updated) => {
        const normalized = this.normalizeUser(updated);
        this._currentUser.set(normalized);
        this.toast.success('Profile updated');
      },
    });
  }

  changePassword(currentPassword: string, newPassword: string): Observable<void> {
    return this.http
      .post<void>('/api/v1/auth/change-password', { currentPassword, newPassword })
      .pipe(tap(() => this.toast.success('Password updated')));
  }

  loadAddresses(): void {
    if (!this.isAuthenticated()) return;
    this.http.get<Address[]>('/api/v1/addresses').subscribe({
      next: (list) => this._addresses.set(list.map((a) => ({ ...a, id: String(a.id) }))),
    });
  }

  saveAddress(address: Address): void {
    const numericId = Number(address.id);
    const isExisting = Number.isInteger(numericId) && numericId > 0 && !String(address.id).startsWith('addr-');
    const payload = {
      label: address.label,
      fullName: address.fullName,
      phone: address.phone,
      line1: address.line1,
      line2: address.line2 ?? null,
      city: address.city,
      state: address.state,
      postalCode: address.postalCode,
      country: address.country || 'India',
      isDefault: address.isDefault,
    };

    const req$ = isExisting
      ? this.http.put<Address>(`/api/v1/addresses/${numericId}`, payload)
      : this.http.post<Address>('/api/v1/addresses', payload);

    req$.subscribe({
      next: (saved) => {
        const normalized = { ...saved, id: String(saved.id) };
        this._addresses.update((list) => {
          const resetDefault = normalized.isDefault ? list.map((a) => ({ ...a, isDefault: false })) : list;
          if (isExisting) {
            return resetDefault.map((a) => (a.id === normalized.id ? normalized : a));
          }
          return [normalized, ...resetDefault];
        });
        this.toast.success('Address saved');
      },
    });
  }

  deleteAddress(id: string): void {
    this.http.delete(`/api/v1/addresses/${id}`).subscribe({
      next: () => {
        this._addresses.update((list) => list.filter((a) => a.id !== String(id)));
        this.toast.info('Address removed');
      },
    });
  }

  setDefaultAddress(id: string): void {
    this.http.patch(`/api/v1/addresses/${id}/default`, {}).subscribe({
      next: () => {
        this._addresses.update((list) => list.map((a) => ({ ...a, isDefault: a.id === String(id) })));
        this.toast.success('Default address updated');
      },
    });
  }

  private handleAuthSuccess(res: AuthResponsePayload, toastMessage: string): void {
    const normalized = this.normalizeUser(res.user);
    this._currentUser.set(normalized);
    this.loadAddresses();
    this.authChannel?.postMessage({ type: 'login' });
    this.toast.success(toastMessage);
  }

  private normalizeUser(user: User): User {
    return { ...user, id: String(user.id) };
  }
}
