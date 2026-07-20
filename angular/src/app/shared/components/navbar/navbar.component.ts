import { UpperCasePipe } from '@angular/common';
import { Component, OnInit, Signal, computed, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatMenuModule } from '@angular/material/menu';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { OAuthService } from 'angular-oauth2-oidc';
import { LocalizationService } from '@shared/state-management/localization/localization.service';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { CurrentUserService } from '@shared/state-management/current-user/current-user.service';
import { User } from '@shared/api-services/user-management/models/user';

@Component({
  selector: 'app-navbar',
  imports: [
    MatIconModule,
    MatButtonModule,
    MatMenuModule,
    RouterLink,
    UpperCasePipe,
    LocalizationPipe,
  ],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss',
})
export class NavbarComponent implements OnInit {
  currentUser: Signal<User>;
  titleIcon: string;
  localizedTitle: string = '';

  constructor(private currentUserState: CurrentUserService) {
    this.currentUser = computed(() => this.currentUserState.currentUser());
  }

  private router: Router = inject(Router);
  private activatedRoute: ActivatedRoute = inject(ActivatedRoute);
  private oauthService: OAuthService = inject(OAuthService);
  private localizationService: LocalizationService =
    inject(LocalizationService);
  ngOnInit(): void {
    this.getCurrentTitle();
    this.getCurrentCulture();
  }

  getCurrentTitle() {
    this.localizedTitle =
      this.activatedRoute.root.firstChild?.snapshot?.data['localizedTitle'];
    this.titleIcon = this.activatedRoute.root.firstChild?.snapshot?.data['icon'];

    this.router.events.subscribe(() => {
      const currentRoute = this.activatedRoute.root.firstChild?.snapshot;
      this.titleIcon = currentRoute?.data['icon'];
      this.localizedTitle = currentRoute?.data['localizedTitle'];
    });
  }

  logout() {
    this.oauthService.logOut();
    window.location.href = 'https://localhost:7287/Identity/Account/Logout';
  }

  changeCulture(culture: string) {
    this.localizationService.culture.set(culture);
    window.location.reload();
  }
  getCurrentCulture(): string {
    const ticketSettings = localStorage.getItem('ticketSettings');
    const settings = JSON.parse(ticketSettings);
    const culture = settings.culture;
    return culture;
  }
}
