export type UserRole = 'Guest' | 'Customer' | 'Support' | 'CatalogManager' | 'Admin';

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
  status: 'Active' | 'Suspended';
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
