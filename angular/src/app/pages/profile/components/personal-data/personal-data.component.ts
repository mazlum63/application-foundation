import { Component, inject } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { IsPasswordStrongValidator } from '@shared/validators/is-password-strong.validators';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatIconModule } from '@angular/material/icon';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { OAuthService } from 'angular-oauth2-oidc';
import { concatMap } from 'rxjs';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-personal-data',
  imports: [
    MatButtonModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatIconModule,
    LocalizationPipe,
  ],
  templateUrl: './personal-data.component.html',
  styleUrl: './personal-data.component.scss',
})
export class PersonalDataComponent {
  private profileManager: ProfileManagementService = inject(
    ProfileManagementService
  );
  private dialogService = inject(DialogService);
  private oauthService: OAuthService = inject(OAuthService);
  public isDeleteOpen = false;

  deletePersonForm: FormGroup = new FormGroup({
    password: new FormControl('', [
      Validators.required,
      Validators.minLength(6),
      Validators.maxLength(255),
      IsPasswordStrongValidator,
    ]),
  });

  userHref =
    'data:text/plain;charset=utf-u,' + encodeURIComponent(this.getUserInfo());

  getUserInfo(): string {
    const userInfos = this.oauthService.getIdentityClaims();
    return JSON.stringify(userInfos);
  }

  openDeleteForm() {
    this.isDeleteOpen = true;
  }

  get password() {
    return this.deletePersonForm.get('password');
  }
  getPasswordErrorMessage() {
    if (
      this.password.untouched ||
      (this.password.touched && this.password.value == '')
    ) {
      return 'HelpdeskGeneral__Form:Error:Required';
    } else if (this.password.invalid) {
      return 'HelpdeskGeneral__Form:Error:Invalid';
    }
    return '';
  }

  deletePerson() {
    this.profileManager
      .deleteUser(this.password.value)
      .subscribe({
        next: () => {
          this.oauthService.logOut();
          window.location.href =
            'https://localhost:7287/Identity/Account/Logout';
        },
      });
  }
}
