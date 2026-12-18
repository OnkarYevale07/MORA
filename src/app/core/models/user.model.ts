export type UserRole = 'guest' | 'customer' | 'support' | 'catalog_manager' | 'admin';

export interface User {
  id: string;
  fullName: string;
  email: string;
  phone: string;
  role: UserRole;
  avatarInitials: string;
  emailVerified: boolean;
  newsletterOptIn: boolean;
  orderSmsAlerts: boolean;
  createdAt: string;
}

export interface CustomerSummary {
  id: string;
  fullName: string;
  email: string;
  phone: string;
  status: 'active' | 'suspended';
  totalOrders: number;
  totalSpent: number;
  lastOrderAt?: string;
  joinedAt: string;
}

export interface RoleDefinition {
  id: string;
  role: UserRole;
  name: string;
  description: string;
  permissions: string[];
  userCount: number;
}
