import { Component, inject } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { IsPasswordConfirmedValidator } from '@shared/validators/is-password-confirmed.validator';
import { MatButtonModule } from '@angular/material/button';
import { IsPasswordStrongValidator } from '@shared/validators/is-password-strong.validators';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { Router } from '@angular/router';
import { concatMap } from 'rxjs';
import { ChangePassword } from '@shared/api-services/profile-management/models/change-password';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-reset-password',
  imports: [
    ReactiveFormsModule,
    MatInputModule,
    MatIconModule,
    MatButtonModule,
    LocalizationPipe,
  ],
  templateUrl: './reset-password.component.html',
  styleUrl: './reset-password.component.scss',
})
export class ResetPasswordComponent {
  private profileManager: ProfileManagementService = inject(
    ProfileManagementService
  );
  private dialogService: DialogService = inject(DialogService);
  private router: Router = inject(Router);
  public currentPasswordHide: boolean = true;
  public passwordHide: boolean = true;

  resetPasswordForm: FormGroup = new FormGroup(
    {
      currentPassword: new FormControl('', [
        Validators.required,
        IsPasswordStrongValidator,
        Validators.minLength(6),
        Validators.maxLength(100),
      ]),
      password: new FormControl('', [
        Validators.required,
        IsPasswordStrongValidator,
        Validators.minLength(6),
        Validators.maxLength(100),
      ]),
      confirmPassword: new FormControl('', [
        Validators.required,
        IsPasswordStrongValidator,
        Validators.minLength(6),
        Validators.maxLength(100),
      ]),
    },
    { validators: IsPasswordConfirmedValidator }
  );

  get passwordGroup() {
    return this.resetPasswordForm.get('passwordGroup');
  }
  get currentPassword() {
    return this.resetPasswordForm.get('currentPassword');
  }
  get password() {
    return this.resetPasswordForm?.get('password');
  }

  get confirmPassword() {
    return this.resetPasswordForm?.get('confirmPassword');
  }

  getCurrentPasswordErrorMessage() {
    if (
      this.currentPassword.untouched ||
      (this.currentPassword?.touched && this.currentPassword.value == '')
    ) {
      return 'HelpdeskGeneral__Form:Error:Required';
    }
    if (this.currentPassword.invalid) {
      return 'HelpdeskGeneral__Form:Error:NotValidPassword';
    }
    return '';
  }
  getPasswordErrorMessage() {
    if (
      this.password.untouched ||
      (this.password?.touched && this.password.value == '')
    ) {
      return 'HelpdeskGeneral__Form:Error:Required';
    }
    if (this.password.invalid) {
      return 'HelpdeskGeneral__Form:Error:NotValidPassword';
    }
    return '';
  }

  getPasswordGroupErrorMessage() {
    if (
      this.password?.touched &&
      this.confirmPassword?.touched &&
      this.resetPasswordForm?.invalid
    ) {
      return 'HelpdeskGeneral__Form:Error:ConfirmPassword';
    }
    return '';
  }

  save() {
    if (this.resetPasswordForm.valid) {
      const model: ChangePassword = {
        currentPassword: this.currentPassword.value,
        passwordGroup: {
          password: this.password.value,
          confirmPassword: this.confirmPassword.value,
        },
      };
      this.profileManager.changePassword(model).subscribe(() => {
        this.router.navigateByUrl('profile');
      });
    }
  }
}
