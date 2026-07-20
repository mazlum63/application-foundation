import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import {
  RouterLink,
  RouterLinkActive,
  RouterOutlet,
  Routes,
} from '@angular/router';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatFormFieldModule } from '@angular/material/form-field';
import { FooterComponent } from '@shared/components/footer/footer.component';
import { NavbarComponent } from '@shared/components/navbar/navbar.component';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatListModule } from '@angular/material/list';
import { PermissionDirective } from '@shared/directives/permission/permission.directive';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { AdminMenuComponent } from './pages/administration/components/admin-menu/admin-menu.component';
import { sideMenuSingleRoutes } from './app.routes';
import { ConfigurationService } from '@shared/services/configuration/configuration.service';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';

@Component({
  selector: 'app-root',
  imports: [
    CommonModule,
    RouterOutlet,
    MatSidenavModule,
    MatFormFieldModule,
    RouterLink,
    RouterLinkActive,
    NavbarComponent,
    FooterComponent,
    MatIconModule,
    MatButtonModule,
    MatListModule,
    AdminMenuComponent,
    PermissionDirective,
    LocalizationPipe,
    MatProgressSpinnerModule,
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
})
export class AppComponent implements OnInit {
  opened: boolean = true;
  public singleRoutes: Routes = sideMenuSingleRoutes;
  constructor(public readonly configuration: ConfigurationService) {}
  ngOnInit(): void {
    this.configuration.configure().subscribe({
      error: (err) => console.error(err),
    });
  }

  openMenu() {
    this.opened = !this.opened;
  }
}
