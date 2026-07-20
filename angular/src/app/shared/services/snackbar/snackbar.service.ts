import { Injectable, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';

@Injectable({
  providedIn: 'root',
})
export class SnackbarService {
  private snackBar = inject(MatSnackBar);

  openSnackBar(
    message: string,
    type: string = 'info',
    action: string = 'close',
    duration: number = 5
  ) {
    this.snackBar.open(message, action, {
      horizontalPosition: 'end',
      verticalPosition: 'bottom',
      duration: duration * 1000,
      panelClass: [type + '-panelType'],
    });
  }
}
