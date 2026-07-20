import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Role } from './models/role';
import { Result, ResultWithValue } from '@shared/models/result';

@Injectable({
  providedIn: 'root',
})
export class RoleManagementService {
  baseUrl = 'https://localhost:7287/api/RoleManagement/';

  constructor(private httpClient: HttpClient) {}

  createRole(roleName: string) {
    const url = `${this.baseUrl}CreateRole?roleName=${roleName}`;
    return this.httpClient.post<Result>(url, {});
  }
  getRoles() {
    const url = `${this.baseUrl}GetRoles`;
    return this.httpClient.get<ResultWithValue<Role[]>>(url);
  }
  getRole(roleId: string) {
    const url = `${this.baseUrl}GetRole?roleId=${roleId}`;
    return this.httpClient.get<ResultWithValue<Role>>(url);
  }
  editRoleName(role: Partial<Role>) {
    const url = `${this.baseUrl}ChangeRoleName`;
    return this.httpClient.put<Result>(url, role);
  }
  deleteRole(roleId: string) {
    const url = `${this.baseUrl}DeleteRole?roleId=${roleId}`;
    return this.httpClient.delete<Result>(url);
  }
}
