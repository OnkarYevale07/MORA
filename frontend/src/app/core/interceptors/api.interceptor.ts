import { HttpClient, HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { Injector, inject } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, catchError, finalize, shareReplay, switchMap, throwError } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AuthService } from '../services/auth.service';
import { LoadingService } from '../services/loading.service';
import { ToastService } from '../services/toast.service';
import { TokenStorageService } from '../services/token-storage.service';

let isHandlingSessionExpiry = false;
let refreshInFlight$: Observable<unknown> | null = null;

function handleExpiredSession(
  injector: Injector,
  router: Router,
  toast: ToastService,
  tokenStorage: TokenStorageService
): void {
  tokenStorage.clear();
  try {
    injector.get(AuthService).clearSession();
  } catch {
    // Fallback if AuthService is not yet instantiated
  }

  if (isHandlingSessionExpiry) {
    return;
  }

  isHandlingSessionExpiry = true;
  toast.error('Session expired', 'Please sign in again to continue.');

  if (!router.url.startsWith('/auth/login')) {
    const returnUrl = router.url && router.url !== '/' ? router.url : undefined;
    router.navigate(['/auth/login'], returnUrl ? { queryParams: { returnUrl } } : undefined);
  }

  setTimeout(() => {
    isHandlingSessionExpiry = false;
  }, 3000);
}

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
 * Enables credentials (HttpOnly cookies) on all `/api` requests.
 */
export const authInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.includes('/api')) {
    return next(req);
  }

  return next(req.clone({ withCredentials: true }));
};

/**
 * Normalizes HTTP and ASP.NET Core ProblemDetails errors into user-facing toast messages,
 * and attempts a single refresh-token rotation on 401 responses.
 */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const toast = inject(ToastService);
  const http = inject(HttpClient);
  const tokenStorage = inject(TokenStorageService);
  const router = inject(Router);
  const injector = inject(Injector);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const isAuthEndpoint = req.url.includes('/auth/login') ||
        req.url.includes('/auth/register') ||
        req.url.includes('/auth/refresh');
      const isSilentCheck = req.headers.has('X-Silent-Auth-Check');

      if (error.status === 401 && !isAuthEndpoint && !req.headers.has('X-Retry-After-Refresh')) {
        if (!refreshInFlight$) {
          refreshInFlight$ = http
            .post<{ accessToken: string }>('/api/v1/auth/refresh', {}, { withCredentials: true })
            .pipe(
              shareReplay(1),
              finalize(() => {
                refreshInFlight$ = null;
              })
            );
        }

        return refreshInFlight$.pipe(
          switchMap(() => {
            isHandlingSessionExpiry = false;
            const retried = req.clone({
              withCredentials: true,
              setHeaders: {
                'X-Retry-After-Refresh': 'true',
              },
            });
            return next(retried);
          }),
          catchError((refreshErr) => {
            if (isSilentCheck) {
              try {
                injector.get(AuthService).clearSession();
              } catch {
                tokenStorage.clear();
              }
            } else {
              handleExpiredSession(injector, router, toast, tokenStorage);
            }
            return throwError(() => refreshErr);
          })
        );
      }

      if (error.status === 401 && isSilentCheck) {
        return throwError(() => error);
      }

      if (error.status === 401 && !isAuthEndpoint) {
        handleExpiredSession(injector, router, toast, tokenStorage);
      } else if (error.status === 401) {
        toast.error('Authentication failed', error.error?.detail || 'Please check your credentials.');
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
  if (req.headers.has('X-Skip-Loading')) {
    return next(req);
  }
  const loading = inject(LoadingService);
  loading.start();
  return next(req).pipe(finalize(() => loading.stop()));
};
