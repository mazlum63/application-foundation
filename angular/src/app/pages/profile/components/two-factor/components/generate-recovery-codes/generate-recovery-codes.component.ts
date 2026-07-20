import { Component, inject, signal } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { RouterLink } from '@angular/router';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { LocalizationPipe } from "@shared/pipes/localization/localization.pipe";

@Component({
    selector: 'app-generate-recovery-codes',
    imports: [RouterLink, MatButtonModule, LocalizationPipe],
    templateUrl: './generate-recovery-codes.component.html',
    styleUrl: './generate-recovery-codes.component.scss'
})
export class GenerateRecoveryCodesComponent {
  private profileManager: ProfileManagementService = inject(
    ProfileManagementService
  );
  recoveryCodes = signal(null);

  generate() {
    this.profileManager.resetRecoveryCodes().subscribe({
      next: (response) => {
        this.recoveryCodes.set(response);
      },
    });
  }
}
