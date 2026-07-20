import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { PermissionsResult } from './models/permission-result';
import { PermissionsChange } from './models/permissions';
import { of } from 'rxjs';
import { Result, ResultWithValue } from '@shared/models/result';

@Injectable({
  providedIn: 'root',
})
export class PermissionManagementService {
  baseUrl = 'https://localhost:7287/api/PermissionManagement/';

  constructor(private httpClient: HttpClient) {}

  getPermissions(providerId: string) {
    const url = `${this.baseUrl}GetPermissions?providerId=${providerId}`;
    return this.httpClient.get<ResultWithValue<PermissionsResult>>(url);
  }
  changePermission(
    providerId: string,
    permissions: Partial<PermissionsChange>
  ) {
    const url = `${this.baseUrl}ChangePermissions?providerId=${providerId}`;
    return this.httpClient.put<Result>(url, permissions);
  }
}
