import { Component, OnInit, inject, signal } from '@angular/core';
import {
  FormGroup,
  FormControl,
  Validators,
  ReactiveFormsModule,
} from '@angular/forms';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { Router } from '@angular/router';
import { QRCodeComponent } from 'angularx-qrcode';
import { of, concatMap } from 'rxjs';
import { User } from '@shared/api-services/user-management/models/user';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { CurrentUserService } from '@shared/state-management/current-user/current-user.service';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-configure-authenticator',

  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatListModule,
    QRCodeComponent,
    LocalizationPipe,
  ],
  templateUrl: './configure-authenticator.component.html',
  styleUrl: './configure-authenticator.component.scss',
})
export class ConfigureAuthenticatorComponent implements OnInit {
  private profileManager: ProfileManagementService = inject(
    ProfileManagementService
  );
  private dialogService: DialogService = inject(DialogService);
  private router: Router = inject(Router);
  public currentUser = signal<User>(null);
  public authenticatorKey: string;
  public isEnabled: boolean = false;
  public qrData: string = '';
  public recoveryCodesCount: number = 0;
  public recoveryCodes = signal(null);

  twoFactorForm: FormGroup = new FormGroup({
    code: new FormControl('', [
      Validators.required,
      Validators.maxLength(6),
      Validators.minLength(6),
      Validators.pattern('[0-9]*'),
    ]),
  });
  constructor(private currentUserState: CurrentUserService) {
    this.currentUser.set(this.currentUserState.currentUser());
  }
  ngOnInit(): void {
    this.twoFactorForm.reset();
    this.getAuthenticatorKey();
  }

  get code() {
    return this.twoFactorForm.get('code');
  }

  getCodeErrorMessage() {
    if (this.code.untouched || (this.code.touched && this.code.value == '')) {
      return 'HelpdeskGeneral__Form:Error:Required';
    } else if (this.code.invalid) {
      return 'HelpdeskGeneral__Form:Error:Invalid';
    }
    return '';
  }

  getAuthenticatorKey() {
    this.profileManager.getAuthenticatorKey().subscribe((response) => {
      this.authenticatorKey = response.value;
      this.qrData = `otpauth://totp/${this.currentUser()?.email}?secret=${response.value}&issuer=AspNet-Helpdesk&digits=6`;
    });
  }

  send() {
    if (this.twoFactorForm.valid) {
      const code = this.code.value;
      this.profileManager
        .enableAuthenticator(code)
        .pipe(
          concatMap((response) => {
            return this.handleDialog(response);
          })
        )
        .subscribe((response) => {
          this.handleResponse(response);
        });
    }
  }

  handleDialog(response) {
    return this.dialogService
      .openDialog(
        {
          code: 'HelpdeskGeneral__Dialog:Header:Success',
          message: 'IdentityAccount__Profile:Page:2FA:DialogMessages:AuthKeyEnabled',
        },
        DialogType.Info
      )
      .pipe(
        concatMap(() => {
          return of(response);
        })
      );
  }

  handleResponse(response) {
    if (response.recoveryCodes) {
      this.recoveryCodes.set(response.recoveryCodes);
    } else {
      this.router.navigate(['/profile/twoFactor']);
    }
  }
}
