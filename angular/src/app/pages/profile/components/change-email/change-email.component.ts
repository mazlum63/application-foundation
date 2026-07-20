import { Component, Signal, computed, inject } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatInputModule } from '@angular/material/input';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { User } from '@shared/api-services/user-management/models/user';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { CurrentUserService } from '@shared/state-management/current-user/current-user.service';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-change-email',
  imports: [
    ReactiveFormsModule,
    MatInputModule,
    MatButtonModule,
    LocalizationPipe,
  ],
  templateUrl: './change-email.component.html',
  styleUrl: './change-email.component.scss',
})
export class ChangeEmailComponent {
  newEmail: FormControl = new FormControl('', [
    Validators.email,
    Validators.required,
  ]);
  currentUser: Signal<User>;
  private dialogService: DialogService = inject(DialogService);
  private profileManager: ProfileManagementService = inject(
    ProfileManagementService
  );
  constructor(private currentUserState: CurrentUserService) {
    this.currentUser = computed(() => this.currentUserState.currentUser());
  }

  getEmailErrorMessage() {
    if (this.newEmail.touched && this.newEmail.value == '') {
      return 'HelpdeskGeneral__Form:Error:Required';
    }
    if (this.newEmail.invalid) {
      return 'HelpdeskGeneral__Form:Error:Invalid';
    }
    return '';
  }

  change() {
    if (this.newEmail.valid) {
      this.profileManager.changeEmail(this.newEmail.value).subscribe();
    }
  }
}
