import { Directive, Input, TemplateRef, ViewContainerRef } from '@angular/core';
import { PermissionManagementService } from '@shared/api-services/permission/permission-management.service';
import { OAuthService } from 'angular-oauth2-oidc';
import { CurrentUserService } from '@shared/state-management/current-user/current-user.service';

@Directive({
  selector: '[appPermission]',
  standalone: true,
})
export class PermissionDirective {
  constructor(
    private templateRef: TemplateRef<unknown>,
    private viewContainerRef: ViewContainerRef,
    private permissionManager: PermissionManagementService,
    private oauthService: OAuthService,
    private currentUserState: CurrentUserService
  ) {}

  isUserLoggedIn = this.oauthService.hasValidAccessToken();

  @Input() set appPermission(value: string) {
    if (this.isNullOrEmpty(value)) {
      this.showTemplate();
    } else if (this.isUserLoggedIn) {
      this.handleLoggedInUser(value);
    }
  }

  private isNullOrEmpty(value: string | null): boolean {
    return value == null || value.trim() === '';
  }

  private handleLoggedInUser(value: string): void {
    if (value === 'auth') {
      this.handleAuth();
    } else {
      this.checkUserPermission(value);
    }
  }

  private handleAuth() {
    const currentUser = this.currentUserState.currentUser();
    if (currentUser) {
      return this.showTemplate();
    }
  }

  private checkUserPermission(value: string): void {
    this.showTemplate();
  }

  private showTemplate(): void {
    this.viewContainerRef.createEmbeddedView(this.templateRef);
  }
}
