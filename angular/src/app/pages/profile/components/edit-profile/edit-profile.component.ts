import { Component, Signal, computed, effect } from '@angular/core';
import {
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { switchMap, tap } from 'rxjs';
import { User } from '@shared/api-services/user-management/models/user';
import { EditProfile } from '@shared/api-services/profile-management/models/edit-profile';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { CurrentUserService } from '@shared/state-management/current-user/current-user.service';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-edit-profile',
  imports: [
    MatIconModule,
    MatFormFieldModule,
    ReactiveFormsModule,
    MatInputModule,
    MatButtonModule,
    LocalizationPipe,
  ],
  templateUrl: './edit-profile.component.html',
  styleUrl: './edit-profile.component.scss',
})
export class EditProfileComponent {
  currentUser: Signal<User> = computed(() =>
    this.currentUserState.currentUser()
  );
  editProfileForm: FormGroup = new FormGroup({
    name: new FormControl('', [Validators.maxLength(255)]),
    surname: new FormControl('', [Validators.maxLength(255)]),
    userName: new FormControl('', [
      Validators.required,
      Validators.minLength(2),
      Validators.maxLength(255),
    ]),
    email: new FormControl(''),
  });

  constructor(
    private currentUserState: CurrentUserService,
    private dialogService: DialogService,
    private profileManager: ProfileManagementService
  ) {
    effect(() => {
      const updatedUser = this.currentUser();
      if (updatedUser) {
        this.editProfileForm.patchValue({
          name: this.currentUser()?.name,
          surname: this.currentUser()?.surname,
          userName: this.currentUser()?.userName,
          email: this.currentUser()?.email,
        });
      }
    });
  }

  get name() {
    return this.editProfileForm.get('name');
  }
  get surname() {
    return this.editProfileForm.get('surname');
  }
  get userName() {
    return this.editProfileForm.get('userName');
  }

  getUsernameErrorMessage() {
    if (this.userName.touched && this.userName.value == '') {
      return 'HelpdeskGeneral__Form:Error:Required';
    }
    if (this.userName.invalid) {
      return 'HelpdeskGeneral__Form:Error:Invalid';
    }
    return '';
  }

  save() {
    if (this.editProfileForm.valid) {
      const profileData = this.getEditProfile();
      this.profileManager
        .editProfile(profileData)
        .pipe(
          switchMap(() => {
            return this.profileManager.getMyProfile();
          })
        )
        .pipe(tap((result) => this.currentUserState.setCurrentUser(result.value)))
        .subscribe({ error: (err) => console.error(err) });
    }
  }

  getEditProfile() {
    const model: EditProfile = {
      name: this.name.value,
      surname: this.surname.value,
      username: this.userName.value,
    };
    return model;
  }
}
