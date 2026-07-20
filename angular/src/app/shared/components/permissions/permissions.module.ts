import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PermissionsComponent } from './permissions.component';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatTabsModule } from '@angular/material/tabs';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';

@NgModule({
  imports: [
    CommonModule,
    MatCheckboxModule,
    MatTabsModule,
    LocalizationPipe,
    PermissionsComponent
  ],
  exports:[PermissionsComponent]
})
export class PermissionsModule {}
