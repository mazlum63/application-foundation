import { HttpStatusCode } from '@angular/common/http';
import { ResponseInfo } from './response-info';

export interface Result {
  isSuccess: boolean;
  isFailure: boolean;
  statusCode: HttpStatusCode;
  responseInfo: ResponseInfo | null;
}

export interface ResultWithValue<T> extends Result {
  value: T;
}