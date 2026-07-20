import { Component, inject } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatButtonModule } from '@angular/material/button';
import { Router, RouterLink } from '@angular/router';
import { concatMap } from 'rxjs';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-disable-two-factor',
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatButtonModule,
    RouterLink,
    LocalizationPipe,
  ],
  templateUrl: './disable-two-factor.component.html',
  styleUrl: './disable-two-factor.component.scss',
})
export class DisableTwoFactorComponent {
  private profileManager: ProfileManagementService = inject(
    ProfileManagementService
  );
  private dialogService: DialogService = inject(DialogService);
  private router: Router = inject(Router);

  disable() {
    this.profileManager.disableAuthenticator().subscribe(() => {
      this.router.navigate(['/profile/twoFactor']);
    });
  }
}
