import { Component, OnInit, Signal, computed, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { Router, RouterLink } from '@angular/router';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { concatMap } from 'rxjs';
import { User } from '@shared/api-services/user-management/models/user';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { CurrentUserService } from '@shared/state-management/current-user/current-user.service';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-two-factor-index',
  imports: [MatButtonModule, RouterLink, LocalizationPipe],
  templateUrl: './two-factor-index.component.html',
  styleUrl: './two-factor-index.component.scss',
})
export class TwoFactorIndexComponent implements OnInit {
  private profileManager: ProfileManagementService = inject(
    ProfileManagementService
  );
  private dialogService: DialogService = inject(DialogService);
  private router: Router = inject(Router);
  public currentUser: Signal<User>;
  public authenticatorKey: string;
  public recoveryCodesCount = 0;

  constructor(private currentUserState: CurrentUserService) {
    this.currentUser = computed(() => this.currentUserState.currentUser());
  }
  ngOnInit(): void {
    this.getAuthenticatorKey();
    this.getRecoveryCodesCount();
  }

  getAuthenticatorKey() {
    this.profileManager.getAuthenticatorKey().subscribe((response) => {
      if (response) {
        this.authenticatorKey = response.value;
      }
    });
  }

  getRecoveryCodesCount() {
    this.profileManager.getRecoveryCodesCount().subscribe((response) => {
      this.recoveryCodesCount = response.value;
    });
  }

  setUpAuthenticatorApp() {
    this.profileManager.createAuthenticatorKey().subscribe(() => {
      this.router.navigateByUrl('profile/twoFactor/configureAuthenticator');
    });
  }
}
