import { Component, OnInit, inject } from '@angular/core';
import { MatSidenavModule } from '@angular/material/sidenav';
import {
  Router,
  RouterLink,
  RouterLinkActive,
  RouterOutlet,
} from '@angular/router';
import { profileRoutes } from './profile.routes';
import { OAuthService } from 'angular-oauth2-oidc';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';

@Component({
  selector: 'app-profile',
  imports: [
    MatSidenavModule,
    RouterOutlet,
    RouterLink,
    RouterLinkActive,
    LocalizationPipe,
  ],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss',
})
export class ProfileComponent implements OnInit {
  private router: Router = inject(Router);
  private oauthService: OAuthService = inject(OAuthService);
  public profileRoutes;
  constructor() {
    this.profileRoutes = profileRoutes.loadChildren();
  }
  ngOnInit(): void {
    const token = this.oauthService.getAccessToken();
    if (!token) {
      this.router.navigateByUrl('/');
    }
  }
}
