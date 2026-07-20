import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import {
  MatDialogActions,
  MatDialogModule,
  MatDialogClose,
  MAT_DIALOG_DATA,
  MatDialogRef,
} from '@angular/material/dialog';
import { MatIconModule } from '@angular/material/icon';
import { ResponseInfo } from '@shared/models/response-info';
import { LocalizationPipe } from '@shared/pipes/localization/localization.pipe';
import { DialogType } from './dialog-type';

@Component({
  selector: 'app-dialog',
  imports: [
    MatButtonModule,
    MatDialogActions,
    MatDialogClose,
    MatDialogModule,
    LocalizationPipe,
    MatIconModule,
  ],
  templateUrl: './dialog.component.html',
  styleUrl: './dialog.component.scss',
})
export class DialogComponent {
  data = inject<{ responseInfo: ResponseInfo; type: DialogType }>(
    MAT_DIALOG_DATA
  );
  dialogRef = inject(MatDialogRef<DialogComponent>);
}
