import { Component, Signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';
import { OAuthService } from 'angular-oauth2-oidc';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { User } from '@shared/api-services/user-management/models/user';
import { CurrentUserService } from '@shared/state-management/current-user/current-user.service';

@Component({
  selector: 'app-home',
  imports: [CommonModule, MatIconModule, LocalizationPipe],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss',
})
export class HomeComponent {
  currentUser: Signal<User>;
  constructor(
    private oauthService: OAuthService,
    private currentUserState: CurrentUserService
  ) {
    this.currentUser = computed(() => this.currentUserState.currentUser());
  }

  login() {
    this.oauthService.initImplicitFlow();
  }
}
