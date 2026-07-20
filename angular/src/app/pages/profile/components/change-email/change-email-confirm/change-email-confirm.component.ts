import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { OAuthService } from 'angular-oauth2-oidc';
import { ChangeEmailConfirm } from '@shared/api-services/profile-management/models/change-email-confirm';
import { ProfileManagementService } from '@shared/api-services/profile-management/profile-management.service';
import { DialogType } from '@shared/services/dialog/component/dialog-type';
import { ResponseInfo } from '@shared/models/response-info';

@Component({
  selector: 'app-change-email-confirm',
  imports: [],
  template: `
`,
})
export class ChangeEmailConfirmComponent implements OnInit {
  private activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  private dialogService: DialogService = inject(DialogService);
  private profileManager: ProfileManagementService = inject(
    ProfileManagementService
  );
  private oauthService: OAuthService = inject(OAuthService);

  ngOnInit(): void {
    this.handleQueryParam();
  }

  handleQueryParam() {
    this.activatedRoute.queryParamMap.subscribe((response) => {
      const userId = response.get('userId');
      const email = response.get('email');
      const code = response.get('code');
      if (userId && email && code) {
        this.complateConfirmation(userId, email, code);
      } else {
        this.handleError();
      }
    });
  }

  complateConfirmation(userId: string, email: string, code: string) {
    const model: ChangeEmailConfirm = {
      userId,
      email,
      code,
    };
    this.profileManager.confirmEmailChange(model).subscribe({
      next: (response) => {
        this.dialogService
          .openDialog(response.responseInfo, DialogType.Success)
          .subscribe(() => {
            this.oauthService.logOut();
            window.location.href =
              'https://localhost:7287/Identity/Account/Logout';
          });
      },
    });
  }
  
  handleError() {
    this.dialogService.openDialog(
      {
        code: 'HelpdeskGeneral__Dialog:Header:Error',
        message: 'HelpdeskGeneral__Dialog:Message:RequiredInfoNotComplete',
      },
      DialogType.Error
    );
  }
}
