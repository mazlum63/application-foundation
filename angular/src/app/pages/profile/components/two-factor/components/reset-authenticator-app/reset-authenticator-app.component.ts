import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { Router } from '@angular/router';
import { concatMap } from 'rxjs';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-reset-authenticator-app',
  imports: [MatButtonModule, LocalizationPipe],
  templateUrl: './reset-authenticator-app.component.html',
  styleUrl: './reset-authenticator-app.component.scss',
})
export class ResetAuthenticatorAppComponent {
  private profileManager: ProfileManagementService = inject(
    ProfileManagementService
  );
  private dialogService: DialogService = inject(DialogService);
  private router = inject(Router);

  reset() {
    this.profileManager.resetAuthenticatorKey().subscribe(() => {
      this.router.navigateByUrl('/profile/twoFactor');
    });
  }
}
