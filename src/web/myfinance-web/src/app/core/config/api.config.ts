import { InjectionToken } from '@angular/core';

/**
 * URL base da API. Hoje os services usam dados mockados; ao integrar o back-end,
 * as chamadas HttpClient para `/api/...` serão prefixadas com este valor pelo apiInterceptor.
 */
export const API_BASE_URL = new InjectionToken<string>('API_BASE_URL', {
  providedIn: 'root',
  factory: () => 'http://localhost:3000',
});
