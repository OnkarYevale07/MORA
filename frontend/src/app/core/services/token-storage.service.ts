import { Injectable, signal } from '@angular/core';

/**
 * Tokens are stored exclusively in HttpOnly cookies set by the backend.
 * This service retains an in-memory-only signal and purges any legacy
 * web-storage keys on initialization.
 */
@Injectable({ providedIn: 'root' })
export class TokenStorageService {
  private readonly _accessToken = signal<string | null>(null);

  readonly accessToken = this._accessToken.asReadonly();

  constructor() {
    this.purgeLegacyStorage();
  }

  setToken(token: string | null): void {
    this._accessToken.set(token);
  }

  clear(): void {
    this._accessToken.set(null);
    this.purgeLegacyStorage();
  }

  private purgeLegacyStorage(): void {
    try {
      sessionStorage.removeItem('mora_access_token');
      localStorage.removeItem('mora_access_token');
      localStorage.removeItem('mora_user_profile');
      localStorage.removeItem('mora_cart');
      localStorage.removeItem('mora_wishlist');
    } catch {
      // Ignore storage errors
    }
  }
}
