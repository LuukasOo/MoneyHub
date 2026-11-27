import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { API_BASE_URL } from '../config/api.config';

/** Prefixa requisições relativas a `/api` com a URL base configurada. */
export const apiInterceptor: HttpInterceptorFn = (req, next) => {
  if (!req.url.startsWith('/api')) return next(req);
  const baseUrl = inject(API_BASE_URL).replace(/\/$/, '');
  return next(req.clone({ url: `${baseUrl}${req.url}`, setHeaders: { Accept: 'application/json' } }));
};
