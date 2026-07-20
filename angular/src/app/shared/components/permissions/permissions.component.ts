import { Component, inject, input, OnInit } from '@angular/core';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatTabsModule } from '@angular/material/tabs';
import {
  PermissionResult,
  PermissionsResult,
} from '@shared/api-services/permission/models/permission-result';
import {
  PermissionProperties,
  PermissionsChange,
} from '@shared/api-services/permission/models/permissions';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { SnackbarService } from '@shared/services/snackbar/snackbar.service';
import { OverlayRef } from '@angular/cdk/overlay';
import { PermissionManagementService } from '@shared/api-services/permission/permission-management.service';
import { MatButton } from '@angular/material/button';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-permissions',
  imports: [MatTabsModule, MatCheckboxModule, LocalizationPipe, MatButton],
  templateUrl: './permissions.component.html',
  styleUrl: './permissions.component.scss',
})
export class PermissionsComponent implements OnInit {
  permissions: PermissionsResult;
  permissionsToSend: PermissionsChange = {
    permissions: [],
  };

  private dialogService: DialogService = inject(DialogService);
  private snackbarService: SnackbarService = inject(SnackbarService);
  private permissionManager: PermissionManagementService = inject(
    PermissionManagementService
  );

  overlayRef = input<OverlayRef>();
  providerId = input<string>('');

  changePermission(permission: PermissionResult) {
    const isPermissionExist = this.permissionsToSend.permissions.filter(
      (p) => p.name == permission.name
    );
    if (isPermissionExist.length === 0) {
      const per: PermissionProperties = {
        name: permission.name,
        isGranted: !permission.isGranted,
      };
      this.permissionsToSend.permissions.push(per);
    } else {
      this.permissionsToSend.permissions =
        this.permissionsToSend.permissions.filter(
          (p) => p.name != permission.name
        );
    }
  }
  ngOnInit(): void {
    this.getPermissions();
  }
  getPermissions() {
    this.permissions = null;
    this.permissionManager.getPermissions(this.providerId()).subscribe({
      next: (response) => {
        this.permissions = response.value;
      },
    });
  }
  savePermission() {
    if (this.permissionsToSend.permissions.length <= 0) {
      this.dialogService.openDialog(
        {
          code: 'HelpdeskGeneral__Dialog:Header:Error',
          message: 'HelpdeskGeneral__Dialog:Message:NoChange',
        },
        DialogType.Error
      );
    } else {
      this.permissionManager
        .changePermission(this.providerId(), this.permissionsToSend)
        .subscribe(() => this.closeModal());
    }
  }

  closeModal() {
    this.overlayRef().detach();
    this.permissions = null;
    this.permissionsToSend.permissions = [];
  }
}
