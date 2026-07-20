import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ResetAuthenticatorAppComponent } from './reset-authenticator-app.component';

describe('ResetAuthenticatorAppComponent', () => {
  let component: ResetAuthenticatorAppComponent;
  let fixture: ComponentFixture<ResetAuthenticatorAppComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ResetAuthenticatorAppComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ResetAuthenticatorAppComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
