export interface Category {
  id: string;
  name: string;
  slug: string;
  icon: string;
  description: string;
  imageUrl: string;
  parentId?: string;
  productCount: number;
  featured: boolean;
}

export interface Brand {
  id: string;
  name: string;
  slug: string;
  description: string;
  country: string;
  active: boolean;
}

export interface ProductVariant {
  id: string;
  sku: string;
  name: string;
  colorName?: string;
  colorHex?: string;
  size?: string;
  capacity?: string;
  price: number;
  originalPrice?: number;
  imageUrl?: string;
  images?: string[];
  stock: number;
  lowStockThreshold: number;
  active: boolean;
}

export interface ProductSpecification {
  label: string;
  value: string;
}

export type ProductStatus = 'active' | 'draft' | 'archived';

export interface Product {
  id: string;
  slug: string;
  name: string;
  brandId: string;
  brandName: string;
  categoryId: string;
  categoryName: string;
  categorySlug: string;
  shortDescription: string;
  description: string;
  price: number;
  originalPrice?: number;
  discountPercent?: number;
  rating: number;
  reviewCount: number;
  images: string[];
  variants: ProductVariant[];
  sku: string;
  stock: number;
  status: ProductStatus;
  featured: boolean;
  isBestSeller: boolean;
  isNewArrival: boolean;
  tags: string[];
  specifications: ProductSpecification[];
  careInstructions?: string;
  warranty?: string;
  deliveryEstimate: string;
  returnWindowDays: number;
  taxRatePercent: number;
  seoTitle?: string;
  seoDescription?: string;
  createdAt: string;
}

export type ProductSortOption = 'relevance' | 'newest' | 'price_asc' | 'price_desc' | 'rating';

export interface ProductFilterState {
  query?: string;
  categorySlug?: string;
  brandIds?: string[];
  minPrice?: number;
  maxPrice?: number;
  minRating?: number;
  minDiscount?: number;
  inStockOnly?: boolean;
  sort?: ProductSortOption;
  page?: number;
  pageSize?: number;
}
