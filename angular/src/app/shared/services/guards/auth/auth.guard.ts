import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { OAuthService } from 'angular-oauth2-oidc';

export const authGuard: CanActivateFn = () => {
  const router: Router = inject(Router);
  const oauthService: OAuthService = inject(OAuthService);

  if (oauthService.hasValidAccessToken() && oauthService.hasValidIdToken()) {
    return true;
  } else {
    router.navigate(['']);
    return false;
  }
};
