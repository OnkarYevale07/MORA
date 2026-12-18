import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, finalize, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { LoadingService } from '../services/loading.service';
import { ToastService } from '../services/toast.service';

/**
 * Prepends the configured API base URL for relative `/api` requests
 * and attaches a correlation ID header for backend request tracing.
 */
export const apiPrefixInterceptor: HttpInterceptorFn = (req, next) => {
  const isRelativeApi = req.url.startsWith('/api');
  const url = isRelativeApi
    ? `${environment.apiBaseUrl.replace(/\/api\/v1$/, '')}${req.url}`
    : req.url;

  const correlationId =
    typeof crypto !== 'undefined' && 'randomUUID' in crypto
      ? crypto.randomUUID()
      : `req-${Date.now()}`;

  const cloned = req.clone({
    url,
    setHeaders: {
      'X-Correlation-ID': correlationId,
    },
  });

  return next(cloned);
};

/**
 * Enables credentials (for HttpOnly/SameSite refresh-token cookies)
 * on API requests without storing secrets in localStorage.
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.includes('/api')) {
    return next(req);
  }
  return next(req.clone({ withCredentials: true }));
};

/**
 * Normalizes HTTP and ASP.NET Core ProblemDetails errors into user-facing toast messages.
 */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const toast = inject(ToastService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status === 401) {
        toast.error('Session expired', 'Please sign in again to continue.');
      } else if (error.status === 403) {
        toast.error('Access denied', 'You do not have permission for this action.');
      } else if (error.status >= 500) {
        toast.error('Server error', 'Something went wrong on the server. Please try again.');
      } else if (error.error?.title) {
        toast.error(error.error.title, error.error.detail);
      }
      return throwError(() => error);
    })
  );
};

/**
 * Tracks active HTTP requests in LoadingService to drive the branded loader overlay.
 */
export const loadingInterceptor: HttpInterceptorFn = (req, next) => {
  const loading = inject(LoadingService);
  loading.start();
  return next(req).pipe(finalize(() => loading.stop()));
};
