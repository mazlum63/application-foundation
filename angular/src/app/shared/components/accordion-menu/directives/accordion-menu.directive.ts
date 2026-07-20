import { AfterViewInit, Directive, ElementRef, HostListener } from '@angular/core';

@Directive({
  selector: '[appAccordionMenu]',
  standalone: true,
})
export class AccordionMenuDirective  implements AfterViewInit{
  headerIcon;
  constructor(public el: ElementRef) {}
  ngAfterViewInit(): void {
    this.headerIcon = this.el.nativeElement.querySelector('[menuIcon]');
    this.headerIcon.style.transition = 'color 0.2s linear';
  }
  @HostListener('click') onClick() {
    const accordionButton = this.el.nativeElement;
    const accordionContainer = accordionButton.nextElementSibling;

    accordionButton.classList.toggle('button-active');
    accordionContainer.classList.toggle('opened');
  }
  @HostListener('mouseover') onHover() {
    this.headerIcon.style.color = '#d40083';
  }
  @HostListener('mouseout') onLeave() {
    this.headerIcon.style.color = '#ccc';
  }
}
