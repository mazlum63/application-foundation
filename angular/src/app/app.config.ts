import { ApplicationConfig } from '@angular/core';
import { provideRouter } from '@angular/router';

import { routes } from './app.routes';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { provideClientHydration } from '@angular/platform-browser';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { AuthConfig, provideOAuthClient } from 'angular-oauth2-oidc';
import { authInterceptor } from '@shared/interceptors/auth/auth.interceptor';
import { languageInterceptor } from '@shared/interceptors/language/language.interceptor';
import { responseInfoInterceptor } from '@shared/interceptors/responseinfo/responseinfo.interceptor';

export const appConfig: ApplicationConfig = {
  providers: [
    provideRouter(routes),
    provideClientHydration(),
    provideAnimationsAsync(),
    provideAnimationsAsync(),
    provideHttpClient(
      withInterceptors([
        authInterceptor,
        languageInterceptor,
        responseInfoInterceptor,
      ])
    ),
    provideOAuthClient(),
    provideAnimationsAsync(),
  ],
};

export const authCodeFlowConfig: AuthConfig = {
  issuer: 'https://localhost:7287/',

  redirectUri: 'http://localhost:4200',

  clientId: 'angular',

  dummyClientSecret: 'angular-secret',

  responseType: 'code',

  scope: 'api openid offline_access',

  customQueryParams: {
    culture: JSON.parse(localStorage.getItem('ticketSettings')).culture ?? 'en',
  },
};
