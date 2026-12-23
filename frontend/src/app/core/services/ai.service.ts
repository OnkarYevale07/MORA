import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Product } from '../models/catalog.model';

export interface AiRecommendationsResponse {
  strategy: string;
  items: Product[];
}

export interface AiSmartSearchIntent {
  cleanTerms: string;
  maxPrice?: number | null;
  minPrice?: number | null;
  minRating?: number | null;
  inStockOnly: boolean;
}

export interface AiSmartSearchResponse {
  query: string;
  intent: AiSmartSearchIntent;
  items: Product[];
}

export interface AiChatResponse {
  reply: string;
  products: Product[];
}

export interface AiGeneratedCopyResponse {
  shortDescription?: string | null;
  description?: string | null;
  seoTitle?: string | null;
  seoDescription?: string | null;
  tags: string[];
}

export interface AiReviewSummaryResponse {
  hasReviews: boolean;
  sentiment: 'positive' | 'mixed' | 'critical' | 'neutral';
  averageRating?: number;
  reviewCount?: number;
  summary: string;
  highlights: string[];
}

@Injectable({ providedIn: 'root' })
export class AiService {
  private readonly http = inject(HttpClient);

  getRecommendations(productId?: string, limit = 4): Observable<AiRecommendationsResponse> {
    let params = new HttpParams().set('limit', String(limit));
    if (productId) {
      params = params.set('productId', String(productId));
    }
    return this.http.get<AiRecommendationsResponse>('/api/v1/ai/recommendations', { params });
  }

  smartSearch(query: string, limit = 24): Observable<AiSmartSearchResponse> {
    const params = new HttpParams().set('q', query).set('limit', String(limit));
    return this.http.get<AiSmartSearchResponse>('/api/v1/ai/smart-search', { params });
  }

  chat(message: string, currentProductId?: string): Observable<AiChatResponse> {
    return this.http.post<AiChatResponse>(
      '/api/v1/ai/chat',
      { message, currentProductId },
      { headers: new HttpHeaders({ 'X-Skip-Loading': 'true' }) }
    );
  }

  generateProductCopy(payload: {
    name: string;
    brandName?: string;
    categoryName?: string;
    price?: number;
  }): Observable<AiGeneratedCopyResponse> {
    return this.http.post<AiGeneratedCopyResponse>('/api/v1/ai/generate-copy', payload);
  }

  getReviewSummary(productId: string): Observable<AiReviewSummaryResponse> {
    return this.http.get<AiReviewSummaryResponse>(`/api/v1/ai/products/${productId}/review-summary`);
  }
}
