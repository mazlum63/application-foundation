import {
  Component,
  OnInit,
  TemplateRef,
  ViewContainerRef,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { ColumnMode, NgxDatatableModule } from '@swimlane/ngx-datatable';
import { Overlay, OverlayRef } from '@angular/cdk/overlay';
import { PortalModule, TemplatePortal } from '@angular/cdk/portal';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';
import { SnackbarService } from '@shared/services/snackbar/snackbar.service';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { MatTabsModule } from '@angular/material/tabs';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { PermissionDirective } from '@shared/directives/permission/permission.directive';
import { EMPTY, concatMap } from 'rxjs';
import { Role } from '@shared/api-services/role-management/models/role';
import { RoleManagementService } from '@shared/api-services/role-management/role-management.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { PermissionsModule } from '@shared/components/permissions/permissions.module';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-roles',
  imports: [
    MatButtonModule,
    MatIconModule,
    NgxDatatableModule,
    MatMenuModule,
    PortalModule,
    MatInputModule,
    FormsModule,
    MatTabsModule,
    MatSidenavModule,
    MatCheckboxModule,
    PermissionDirective,
    LocalizationPipe,
    PermissionsModule,
  ],
  templateUrl: './roles.component.html',
  styleUrl: './roles.component.scss',
})
export class RolesComponent implements OnInit {
  private overlay: Overlay = inject(Overlay);
  private viewContainerRef: ViewContainerRef = inject(ViewContainerRef);
  private snackbarService: SnackbarService = inject(SnackbarService);
  private dialogService: DialogService = inject(DialogService);
  private roleManager: RoleManagementService = inject(RoleManagementService);

  roleModal = viewChild<TemplateRef<unknown>>('roleModal');
  private roleOverlayRef: OverlayRef;

  rolePermissionModal = viewChild<TemplateRef<unknown>>('rolePermissionModal');
  public rolePermissionOverlayRef: OverlayRef;

  rolename = '';
  currentRole = signal<Role | null>(null);
  roles = signal<Role[]>([]);
  columnMode = ColumnMode;

  ngOnInit(): void {
    this.getRoles();
  }

  createRole() {
    this.rolename = '';
    this.currentRole.set(null);
    this.openRoleModal();
  }
  editRole(role: Role) {
    this.rolename = '';
    this.currentRole.set(role);
    this.openRoleModal();
  }
  openRoleModal() {
    this.roleOverlayRef = this.createOverlay();
    this.roleOverlayRef.attach(
      new TemplatePortal(this.roleModal(), this.viewContainerRef)
    );
  }
  closeRoleModal() {
    this.roleOverlayRef.detach();
    this.rolename = '';
    this.currentRole.set(null);
  }

  createOverlay() {
    const newOverlay = this.overlay.create({
      positionStrategy: this.overlay
        .position()
        .global()
        .centerHorizontally()
        .centerVertically(),
      hasBackdrop: true,
    });

    return newOverlay;
  }

  getRoles() {
    this.roleManager.getRoles().subscribe((response) => {
      this.roles.set(response.value);
    });
  }

  save() {
    if (this.rolename) {
      if (this.currentRole()) {
        const model: Role = {
          id: this.currentRole().id,
          name: this.rolename,
        };
        this.roleManager.editRoleName(model).subscribe({
          next: () => {
            this.ngOnInit();
            this.closeRoleModal();
          },
        });
      } else {
        this.roleManager.createRole(this.rolename).subscribe({
          next: () => {
            this.ngOnInit();
            this.closeRoleModal();
          },
        });
      }
    }
  }

  editRolePermission(role: Role) {
    this.currentRole.set(role);
    this.openRolePermissionModal();
  }

  openRolePermissionModal() {
    this.rolePermissionOverlayRef = this.createOverlay();
    this.rolePermissionOverlayRef.attach(
      new TemplatePortal(this.rolePermissionModal(), this.viewContainerRef)
    );
  }

  deleteRole(roleId: string) {
    this.dialogService
      .openDialog(
        {
          code: 'HelpdeskGeneral__Dialog:Header:Warning',
          message: 'HelpdeskGeneral__Dialog:Message:AreYouSure',
        },
        DialogType.Warning
      )
      .pipe(
        concatMap((response) => {
          if (response) {
            return this.roleManager.deleteRole(roleId);
          } else {
            return EMPTY;
          }
        })
      )
      .subscribe(() => this.ngOnInit());
  }
}
