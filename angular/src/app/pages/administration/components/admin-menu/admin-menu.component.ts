import { Component } from '@angular/core';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { AccordionMenuComponent } from '@shared/components/accordion-menu/accordion-menu.component';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink } from '@angular/router';
import { ListItemDirective } from '@shared/components/accordion-menu/directives/list-item.directive';

@Component({
  selector: 'app-admin-menu',
  imports: [
    LocalizationPipe,
    AccordionMenuComponent,
    MatIconModule,
    RouterLink,
    ListItemDirective,
  ],
  templateUrl: './admin-menu.component.html',
  styleUrl: './admin-menu.component.scss',
})
export class AdminMenuComponent {}
