import {
  HttpErrorResponse,
  HttpInterceptorFn,
  HttpResponse,
  HttpStatusCode,
} from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, tap, throwError } from 'rxjs';
import { DialogService } from '@shared/services/dialog/dialog.service';
import { DialogType } from '@shared/services/dialog/component/dialog-type';
import { ResponseInfo } from '@shared/models/response-info';
import { Result, ResultWithValue } from '@shared/models/result';

export const responseInfoInterceptor: HttpInterceptorFn = (req, next) => {
  const dialogService: DialogService = inject(DialogService);

  return next(req).pipe(
    tap((event: HttpResponse<Result | ResultWithValue<unknown>>) => {
      if ((event.body as Result) || (event.body as ResultWithValue<unknown>)) {
        if (event.body.responseInfo) {
          dialogService.openDialog(event.body.responseInfo, DialogType.Success);
        }
      }
    }),
    catchError((error: HttpErrorResponse) => {
      return throwError(() => {
        if (
          (error.error as Result | ResultWithValue<unknown>) &&
          error.error.responseInfo
        ) {
          dialogService.openDialog(error.error.responseInfo, DialogType.Error);
          return error;
        } else {
          const responseInfo: ResponseInfo = {
            code: 'ExceptionHandling__InvalidRequest',
            message: 'ExceptionHandling__Default',
            details: null,
            data: null,
          };
          dialogService.openDialog(responseInfo, DialogType.Error);
        }
        return error;
      });
    })
  );
};
