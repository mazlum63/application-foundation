import {
  HttpErrorResponse,
  HttpInterceptorFn,
  HttpStatusCode,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { OAuthService } from 'angular-oauth2-oidc';
import { catchError, throwError } from 'rxjs';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { DialogType } from '@shared/services/dialog/component/dialog-type';
import { ResponseInfo } from '@shared/models/response-info';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const oauthService: OAuthService = inject(OAuthService);
  const dialogService: DialogService = inject(DialogService);
  const token = oauthService.getAccessToken();
  if (token) {
    req = req.clone({
      setHeaders: {
        Authorization: `Bearer ${token}`,
      },
    });
  }

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      if (error.status == HttpStatusCode.Unauthorized) {
        if (
          oauthService.hasValidAccessToken() &&
          oauthService.hasValidIdToken()
        )
          oauthService.tryLoginImplicitFlow();
        else {
          oauthService.logOut();
          window.location.href =
            'https://localhost:7287/Identity/Account/Logout';
        }
      }
      return throwError(() => {
        return error;
      });
    })
  );
};
