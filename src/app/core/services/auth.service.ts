import { Injectable, computed, inject, signal } from '@angular/core';
import { MOCK_ADDRESSES } from '../data/mock-orders.data';
import { Address } from '../models/order.model';
import { User, UserRole } from '../models/user.model';
import { ToastService } from './toast.service';

const PROFILE_STORAGE_KEY = 'mora_user_profile';

const DEFAULT_USERS: Record<Exclude<UserRole, 'guest'>, User> = {
  customer: {
    id: 'cust-1',
    fullName: 'Aarav Mehta',
    email: 'aarav.mehta@example.com',
    phone: '+91 98765 43210',
    role: 'customer',
    avatarInitials: 'AM',
    emailVerified: true,
    newsletterOptIn: true,
    orderSmsAlerts: true,
    createdAt: '2026-02-14T08:00:00Z',
  },
  admin: {
    id: 'admin-1',
    fullName: 'Kavya Sharma',
    email: 'admin@mora.store',
    phone: '+91 98000 11223',
    role: 'admin',
    avatarInitials: 'KS',
    emailVerified: true,
    newsletterOptIn: false,
    orderSmsAlerts: false,
    createdAt: '2026-01-01T08:00:00Z',
  },
  catalog_manager: {
    id: 'catmgr-1',
    fullName: 'Vikram Rao',
    email: 'catalog@mora.store',
    phone: '+91 98000 22334',
    role: 'catalog_manager',
    avatarInitials: 'VR',
    emailVerified: true,
    newsletterOptIn: false,
    orderSmsAlerts: false,
    createdAt: '2026-01-15T08:00:00Z',
  },
  support: {
    id: 'support-1',
    fullName: 'Ananya Verma',
    email: 'support@mora.store',
    phone: '+91 98000 33445',
    role: 'support',
    avatarInitials: 'AV',
    emailVerified: true,
    newsletterOptIn: false,
    orderSmsAlerts: false,
    createdAt: '2026-02-01T08:00:00Z',
  },
};

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly toast = inject(ToastService);

  private readonly _currentUser = signal<User | null>(this.loadStoredProfile());
  private readonly _addresses = signal<Address[]>(structuredClone(MOCK_ADDRESSES));

  readonly currentUser = this._currentUser.asReadonly();
  readonly isAuthenticated = computed(() => this._currentUser() !== null);
  readonly isAdmin = computed(() => {
    const role = this._currentUser()?.role;
    return role === 'admin' || role === 'catalog_manager' || role === 'support';
  });
  readonly addresses = this._addresses.asReadonly();

  login(role: Exclude<UserRole, 'guest'> = 'customer', email?: string): void {
    const base = DEFAULT_USERS[role] ?? DEFAULT_USERS.customer;
    const user: User = email ? { ...base, email } : { ...base };
    this._currentUser.set(user);
    this.saveStoredProfile(user);
    this.toast.success(`Welcome back, ${user.fullName}`);
  }

  register(fullName: string, email: string, phone: string): void {
    const initials = fullName
      .split(' ')
      .filter(Boolean)
      .slice(0, 2)
      .map((n) => n[0].toUpperCase())
      .join('') || 'U';
    const user: User = {
      id: `cust-${Date.now()}`,
      fullName,
      email,
      phone,
      role: 'customer',
      avatarInitials: initials,
      emailVerified: true,
      newsletterOptIn: true,
      orderSmsAlerts: true,
      createdAt: new Date().toISOString(),
    };
    this._currentUser.set(user);
    this.saveStoredProfile(user);
    this.toast.success('Account created', `Welcome to MORA, ${fullName}`);
  }

  logout(): void {
    this._currentUser.set(null);
    this.saveStoredProfile(null);
    this.toast.info('Signed out');
  }

  updateProfile(patch: Partial<Pick<User, 'fullName' | 'email' | 'phone' | 'newsletterOptIn' | 'orderSmsAlerts'>>): void {
    const current = this._currentUser();
    if (!current) return;
    const fullName = patch.fullName ?? current.fullName;
    const avatarInitials = fullName
      .split(' ')
      .filter(Boolean)
      .slice(0, 2)
      .map((n) => n[0].toUpperCase())
      .join('') || current.avatarInitials;
    const updated: User = { ...current, ...patch, avatarInitials };
    this._currentUser.set(updated);
    this.saveStoredProfile(updated);
    this.toast.success('Profile updated');
  }

  saveAddress(address: Address): void {
    const exists = this._addresses().some((a) => a.id === address.id);
    this._addresses.update((list) => {
      const resetDefault = address.isDefault ? list.map((a) => ({ ...a, isDefault: false })) : list;
      if (exists) {
        return resetDefault.map((a) => (a.id === address.id ? address : a));
      }
      return [address, ...resetDefault];
    });
    this.toast.success('Address saved');
  }

  deleteAddress(id: string): void {
    this._addresses.update((list) => list.filter((a) => a.id !== id));
    this.toast.info('Address removed');
  }

  setDefaultAddress(id: string): void {
    this._addresses.update((list) =>
      list.map((a) => ({ ...a, isDefault: a.id === id }))
    );
    this.toast.success('Default address updated');
  }

  private loadStoredProfile(): User | null {
    try {
      const raw = localStorage.getItem(PROFILE_STORAGE_KEY);
      return raw ? JSON.parse(raw) : null;
    } catch {
      return null;
    }
  }

  private saveStoredProfile(user: User | null): void {
    try {
      if (user) {
        localStorage.setItem(PROFILE_STORAGE_KEY, JSON.stringify(user));
      } else {
        localStorage.removeItem(PROFILE_STORAGE_KEY);
      }
    } catch {
      // Ignore storage errors
    }
  }
}
