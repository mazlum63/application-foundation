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
import { MatSelectModule } from '@angular/material/select';
import {
  ColumnMode,
  NgxDatatableModule,
  PageEvent,
} from '@swimlane/ngx-datatable';
import { MatMenuModule } from '@angular/material/menu';
import { Overlay, OverlayRef } from '@angular/cdk/overlay';
import { TemplatePortal } from '@angular/cdk/portal';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { SnackbarService } from '@shared/services/snackbar/snackbar.service';
import { PermissionDirective } from '@shared/directives/permission/permission.directive';
import { concatMap, EMPTY } from 'rxjs';
import {
  UsersData,
  User,
} from '@shared/api-services/user-management/models/user';
import { UserManagementService } from '@shared/api-services/user-management/user-management.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { PermissionsComponent } from '@shared/components/permissions/permissions.component';
import { UserFormComponent } from './components/user-form/user-form.component';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { DialogType } from '@shared/services/dialog/component/dialog-type';

@Component({
  selector: 'app-users',
  imports: [
    MatButtonModule,
    MatIconModule,
    NgxDatatableModule,
    MatMenuModule,
    MatSelectModule,
    PermissionDirective,
    LocalizationPipe,
    PermissionsComponent,
    UserFormComponent,
    MatInputModule,
    MatCheckboxModule,
  ],
  providers: [LocalizationPipe],
  templateUrl: './users.component.html',
  styleUrl: './users.component.scss',
})
export class UsersComponent implements OnInit {
  private userManager: UserManagementService = inject(UserManagementService);
  private viewContainerRef: ViewContainerRef = inject(ViewContainerRef);
  private overlay: Overlay = inject(Overlay);
  private dialogService: DialogService = inject(DialogService);
  private snackbarService: SnackbarService = inject(SnackbarService);

  createUserModal = viewChild<TemplateRef<unknown>>('createUserModal');
  public userOverlayRef: OverlayRef;

  userPermissionModal = viewChild<TemplateRef<unknown>>('userPermissionModal');
  public userPermissionOverlayRef: OverlayRef;

  public usersData = signal<UsersData | null>(null);
  public currentUser = signal<User | null>(null);
  public columnMode = ColumnMode;
  public pageNumber = 0;
  public pageLimit = 5;
  public searchTerm: string | null;

  constructor(private localizationPipe: LocalizationPipe) {}

  messages = {
    emptyMessage: '',
    totalMessage: this.localizationPipe.transform('HelpdeskGeneral__Table:Footer'),
    selectedMessage: '',
  };

  ngOnInit(): void {
    this.usersData.set(null);
    this.setPage({
      count: 0,
      pageSize: this.pageLimit,
      limit: this.pageLimit,
      offset: 0,
    });
  }

  setPage(page: PageEvent) {
    this.pageNumber = page.offset;
    if (this.searchTerm == null || this.searchTerm == '') {
      this.getUsers(page.offset, this.pageLimit);
    } else {
      this.getFilteredUsers(this.pageNumber, this.pageLimit, this.searchTerm);
    }
  }

  getFilteredUsers(pageNumber: number, takeCount: number, searchTerm: string) {
    this.userManager.getUsers(pageNumber, takeCount, searchTerm).subscribe({
      next: (response) => {
        this.usersData.set(response.value);
      },
    });
  }

  getUsers(pageNumber: number, takeCount: number) {
    this.userManager.getUsers(pageNumber, takeCount).subscribe({
      next: (response) => {
        this.usersData.set(response?.value);
      },
    });
  }

  updateFilter(event) {
    this.searchTerm = event.target.value.toLowerCase();
    this.getFilteredUsers(0, this.pageLimit, this.searchTerm);
  }

  createUser() {
    this.currentUser.set(null);
    this.openUserModal();
  }

  editUser(user: User) {
    this.currentUser.set(user);
    this.openUserModal();
  }

  openUserModal() {
    this.userOverlayRef = this.createOverlay();
    this.userOverlayRef?.attach(
      new TemplatePortal(this.createUserModal(), this.viewContainerRef)
    );
  }

  deleteUser(userId: string) {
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
            return this.userManager.deleteUser(userId);
          } else {
            return EMPTY;
          }
        })
      )
      .subscribe(() => this.ngOnInit());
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

  editUserPermission(user: User) {
    this.currentUser.set(user);
    this.openPermissionModal();
  }

  openPermissionModal() {
    this.userPermissionOverlayRef = this.createOverlay();
    this.userPermissionOverlayRef.attach(
      new TemplatePortal(this.userPermissionModal(), this.viewContainerRef)
    );
  }

  isUserActive(user: User): boolean {
    return this.userManager.isUserActive(user);
  }
}
