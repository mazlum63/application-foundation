import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { catchError, map, Observable, of } from 'rxjs';
import { PermissionManagementService } from '@shared/api-services/permission/permission-management.service';
import { OAuthService } from 'angular-oauth2-oidc';

export const permissionGuard: CanActivateFn = (route) => {
  const router: Router = inject(Router);
  const oauthService: OAuthService = inject(OAuthService);

  const requiredPolicy = route.data['requiredPolicy'] || '';
  if (!requiredPolicy) {
    return true;
  }

  const token = oauthService.hasValidAccessToken() && oauthService.hasValidIdToken();
  if (!token) {
    router.navigate(['']);
    return of(false);
  }

  return checkPermission(requiredPolicy).pipe(
    map((hasPermission) => {
      if (!hasPermission) {
        router.navigate(['']);
      }
      return hasPermission;
    }),
    catchError(() => {
      router.navigate(['']);
      return of(false);
    })
  );
};

const checkPermission = (requiredPolicy: string): Observable<boolean> => {
  const permissionManager = inject(PermissionManagementService);
  return permissionManager.hasPermission(requiredPolicy).pipe(
    map((response) => response),
    catchError(() => of(false))
  );
};
