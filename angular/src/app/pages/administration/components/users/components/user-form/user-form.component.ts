import {
  Component,
  inject,
  input,
  OnInit,
  output,
  signal,
} from '@angular/core';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { MatTabsModule } from '@angular/material/tabs';
import {
  AbstractControl,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  Validators,
} from '@angular/forms';
import { IsPasswordStrongValidator } from '@shared/validators/is-password-strong.validators';
import { OverlayRef } from '@angular/cdk/overlay';
import { Role } from '@shared/api-services/role-management/models/role';
import { RoleManagementService } from '@shared/api-services/role-management/role-management.service';
import { User } from '@shared/api-services/user-management/models/user';
import { UserManagementService } from '@shared/api-services/user-management/user-management.service';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-user-form',
  imports: [
    LocalizationPipe,
    MatTabsModule,
    ReactiveFormsModule,
    MatInputModule,
    MatCheckboxModule,
    MatButtonModule,
    MatIconModule,
  ],
  templateUrl: './user-form.component.html',
  styleUrl: './user-form.component.scss',
})
export class UserFormComponent implements OnInit {
  overlayRef = input<OverlayRef>();
  currentUser = input<User | null>(null);
  resetUsers = output();

  private userManager: UserManagementService = inject(UserManagementService);
  private roleManager: RoleManagementService = inject(RoleManagementService);

  public passOpen = signal<boolean>(false);
  public roles: Role[];

  public userModalForm: FormGroup = new FormGroup({
    username: new FormControl<string>('', [
      Validators.required,
      Validators.minLength(2),
      Validators.maxLength(255),
    ]),
    password: new FormControl<string>('', [
      IsPasswordStrongValidator,
      this.currentUser() ? Validators.required : Validators.nullValidator,
    ]),
    name: new FormControl<string>(''),
    surname: new FormControl<string>(''),
    email: new FormControl<string>('', [Validators.required, Validators.email]),
    phone: new FormControl<string>(''),
    active: new FormControl<boolean>(false),
    lockoutEnabled: new FormControl<boolean>(false),
    userRoles: new FormGroup({}),
  });

  ngOnInit(): void {
    this.handleForm();
    this.addCurrentUser();
  }

  save() {
    if (this.userModalForm.invalid) return;

    const formValue = this.userModalForm.value;
    const saveObservable = this.currentUser()
      ? this.userManager.editUser(this.currentUser()?.id, formValue)
      : this.userManager.createUser(formValue);

    saveObservable.subscribe(() => {
      this.resetUsers.emit();
      this.closeUserModal();
    });
  }

  get userRoles() {
    return this.userModalForm.get('userRoles') as FormGroup;
  }

  addRolesChecbox() {
    this.roles.map((role: Role) => {
      let checkboxControl: FormControl;
      if (this.currentUser() && this.currentUser().roles.includes(role.name)) {
        checkboxControl = new FormControl(true);
      } else {
        checkboxControl = new FormControl(false);
      }
      this.userRoles.addControl(role.name, checkboxControl);
    });
  }

  handleIsUserActive(): boolean {
    if (!this.currentUser()) {
      return false;
    }

    const lockoutEndDate = this.currentUser()?.lockoutEnd;
    const date = new Date(lockoutEndDate);
    const nowTime = new Date(Date.now());
    if (date > nowTime) {
      return false;
    } else {
      return true;
    }
  }

  closeUserModal() {
    this.overlayRef().detach();
  }

  togglePassVisibility() {
    this.passOpen.set(!this.passOpen());
  }

  handleForm() {
    this.roleManager.getRoles().subscribe((response) => {
      this.roles = response.value;
      if (this.roles) {
        this.addRolesChecbox();
      }
    });
  }

  addCurrentUser() {
    this.userModalForm.patchValue({
      username: this.currentUser()?.userName,
      name: this.currentUser()?.name,
      surname: this.currentUser()?.surname,
      email: this.currentUser()?.email,
      phone: this.currentUser()?.phoneNumber,
      active: this.userManager.isUserActive(this.currentUser()),
      lockoutEnabled: this.currentUser()?.lockoutEnabled,
    });
  }

  get username() {
    return this.userModalForm.get('username');
  }

  get password() {
    return this.userModalForm.get('password');
  }

  get email() {
    return this.userModalForm.get('email');
  }

  public getInputErrorMessage(input: AbstractControl): string {
    if (input.touched && input.value == '') {
      return 'HelpdeskGeneral__Form:Error:Required';
    }
    if (input.invalid) {
      return 'HelpdeskGeneral__Form:Error:Invalid';
    }
    return '';
  }
}
