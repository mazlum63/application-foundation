import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ConfigureAuthenticatorComponent } from './configure-authenticator.component';

describe('ConfigureAuthenticatorComponent', () => {
  let component: ConfigureAuthenticatorComponent;
  let fixture: ComponentFixture<ConfigureAuthenticatorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ConfigureAuthenticatorComponent]
    })
    .compileComponents();
    
    fixture = TestBed.createComponent(ConfigureAuthenticatorComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
