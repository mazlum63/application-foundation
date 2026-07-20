import { ComponentFixture, TestBed } from '@angular/core/testing';

import { TwoFactorIndexComponent } from './two-factor-index.component';

describe('TwoFactorIndexComponent', () => {
  let component: TwoFactorIndexComponent;
  let fixture: ComponentFixture<TwoFactorIndexComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TwoFactorIndexComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(TwoFactorIndexComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
