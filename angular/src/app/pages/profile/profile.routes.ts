import { Route, Routes } from '@angular/router';
import { ChangeEmailComponent } from './components/change-email/change-email.component';
import { EditProfileComponent } from './components/edit-profile/edit-profile.component';
import { PersonalDataComponent } from './components/personal-data/personal-data.component';
import { ResetPasswordComponent } from './components/reset-password/reset-password.component';
import { ConfigureAuthenticatorComponent } from './components/two-factor/components/configure-authenticator/configure-authenticator.component';
import { DisableTwoFactorComponent } from './components/two-factor/components/disable-two-factor/disable-two-factor.component';
import { GenerateRecoveryCodesComponent } from './components/two-factor/components/generate-recovery-codes/generate-recovery-codes.component';
import { ResetAuthenticatorAppComponent } from './components/two-factor/components/reset-authenticator-app/reset-authenticator-app.component';
import { TwoFactorIndexComponent } from './components/two-factor/components/two-factor-index/two-factor-index.component';
import { ProfileComponent } from './profile.component';
import { authGuard } from '@shared/services/guards/auth/auth.guard';
import { ChangeEmailConfirmComponent } from './components/change-email/change-email-confirm/change-email-confirm.component';

export const routes: Routes = [
  {
    path: '',
    component: ProfileComponent,
    children: [
      { path: '', redirectTo: 'edit', pathMatch: 'full' },
      {
        path: 'edit',
        title: 'Profile',
        component: EditProfileComponent,
        data: { localizedTitle: 'IdentityAccount__Profile:Page:Title' },
      },
      {
        path: 'email',
        title: 'Email',
        component: ChangeEmailComponent,
        data: { localizedTitle: 'IdentityAccount__Profile:Page:Email:Title' },
      },
      {
        path: 'resetPassword',
        title: 'Password',
        component: ResetPasswordComponent,
        data: { localizedTitle: 'IdentityAccount__Profile:Page:Password:Title' },
      },
      {
        path: 'twoFactor',
        title: 'Two Factor Authentication',
        data: { localizedTitle: 'IdentityAccount__Profile:Page:2FA:General:Header:With2FA' },
        children: [
          {
            path: '',
            component: TwoFactorIndexComponent,
            title: 'Two Factor Authentication',
            data: { localizedTitle: 'IdentityAccount__Profile:Page:2FA:General:Header:With2FA' },
          },
          {
            path: 'configureAuthenticator',
            title: 'Configure Authenticator',
            component: ConfigureAuthenticatorComponent,
            data: { localizedTitle: 'IdentityAccount__Profile:Page:2FA:Configure:Header:Title' },
          },
          {
            path: 'disableAuthenticator',
            title: 'Disable Two Factor Authentication',
            component: DisableTwoFactorComponent,
            data: { localizedTitle: 'IdentityAccount__Profile:Page:2FA:Disable:Title' },
          },
          {
            path: 'resetAuthenticator',
            title: 'Reset Two Factor Authentication',
            component: ResetAuthenticatorAppComponent,
            data: { localizedTitle: 'IdentityAccount__Profile:Page:2FA:ResetAuthenticator:Title' },
          },
          {
            path: 'generateRecoveryCodes',
            title: 'Generate Recovery Codes',
            component: GenerateRecoveryCodesComponent,
            data: {
              localizedTitle: 'IdentityAccount__Profile:Page:2FA:GenerateRecoveryCodes:Title',
            },
          },
        ],
      },
      {
        path: 'personalData',
        title: 'Personal Data',
        component: PersonalDataComponent,
        data: { localizedTitle: 'IdentityAccount__Profile:Page:PersonalData:Title' },
      },
    ],
  },
];

export const profileRoutes: Route = {
  path: 'profile',
  title: 'Profile',
  loadChildren: () => routes,
  data: { icon: 'manage_accounts', localizedTitle: 'IdentityAccount__Profile:Page:Title' },
  canActivate: [authGuard],
};

export const confirmEmailRoute: Route = {
  path: 'ConfirmEmailChange',
  title: 'Confirm Change Email',
  component: ChangeEmailConfirmComponent,
  data: {
    icon: 'warning',
    localizedTitle: 'HelpdeskGeneral__ConfirmChangeEmail:Title',
  },
};
