import { CommonModule } from '@angular/common';
import {
  Component,
  ContentChild,
  input,
  TemplateRef,
} from '@angular/core';
import { AccordionMenuDirective } from './directives/accordion-menu.directive';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-accordion-menu',
  imports: [CommonModule, AccordionMenuDirective, MatIconModule],
  templateUrl: './accordion-menu.component.html',
  styleUrl: './accordion-menu.component.scss',
})
export class AccordionMenuComponent {
  dropdownClass = input<string>();
  buttonClass = input<string>();
  @ContentChild('header') headerTemplate: TemplateRef<unknown>;
  @ContentChild('menu') containerTemplate: TemplateRef<unknown>;
  opened: boolean = true;
}
