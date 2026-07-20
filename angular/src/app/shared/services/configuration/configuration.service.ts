import { Injectable } from '@angular/core';
import { CurrentUserService } from '@shared/state-management/current-user/current-user.service';
import { LocalizationService } from '@shared/state-management/localization/localization.service';
import { OAuthService, JwksValidationHandler } from 'angular-oauth2-oidc';
import { finalize, switchMap, Observable, from, EMPTY, tap } from 'rxjs';
import { authCodeFlowConfig } from '../../../app.config';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { LocalizationManagementService } from '@shared/api-services/localization/localization-management.service';

@Injectable({
  providedIn: 'root',
})
export class ConfigurationService {
  isAppConfigured = false;
  constructor(
    private oauthService: OAuthService,
    private currentUserState: CurrentUserService,
    private profile: ProfileManagementService,
    public localizationState: LocalizationService,
    public localizationService: LocalizationManagementService
  ) {}

  configure(): Observable<void> {
    return this.configureSingleSignOn().pipe(
      switchMap(() => this.localizationService.getLocalizationStrings(this.localizationState.culture())),
      tap((localizationResult) =>
        this.localizationState.localizationStrings.set(
          localizationResult.value
        )
      ),
      switchMap(() => {
        if (
          this.oauthService.hasValidAccessToken() &&
          this.oauthService.hasValidIdToken()
        ) {
          return this.profile.getMyProfile();
        }
        return EMPTY;
      }),
      tap((userResult) => this.currentUserState.currentUser.set(userResult.value)),
      finalize(() => {
        this.isAppConfigured = true;
      }),
      switchMap(() => EMPTY)
    );
  }

  configureSingleSignOn(): Observable<boolean> {
    this.oauthService.configure(authCodeFlowConfig);
    this.oauthService.tokenValidationHandler = new JwksValidationHandler();

    return from(this.oauthService.loadDiscoveryDocumentAndTryLogin());
  }
}
