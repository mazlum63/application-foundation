import { Injectable, inject } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { DialogComponent } from './component/dialog.component';
import { DialogType } from './component/dialog-type';
import { ResponseInfo } from '@shared/models/response-info';

@Injectable({
  providedIn: 'root',
})
export class DialogService {
  private dialog = inject(MatDialog);
  openDialog(responseInfo: Partial<ResponseInfo>, type: DialogType) {
    const dialogRef = this.dialog.open(DialogComponent, {
      minWidth: '500px',
      data: { responseInfo, type },
    });
    return dialogRef.afterClosed();
  }
}
