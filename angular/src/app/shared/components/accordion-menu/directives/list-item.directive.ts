import {
  AfterViewInit,
    Directive,
    ElementRef,
    HostBinding,
    HostListener,
  } from '@angular/core';
  
  @Directive({
    selector: '[appListItem]',
    standalone: true,
  })
  export class ListItemDirective implements AfterViewInit{
    constructor(public el: ElementRef) {}
  
    ngAfterViewInit(): void {
      Array.from(this.el.nativeElement.querySelectorAll("a")).map((element: HTMLElement) => {
        element.style.width = '100%';
        element.style.height = '100%';
        element.style.display = 'block';
        element.style.padding = '10px 10px 10px 20px';
        element.style.color = '#ccc';
        element.style.textDecoration = 'none';
      });
    }
  
    @HostBinding('style.backgroundColor') bgColor: string;
    @HostListener('mouseover')
    changeBackGround() {
      this.bgColor = '#303030';
    }
    @HostListener('mouseout')
    removeBackGround() {
      this.bgColor = 'initial';
    }
  }
  