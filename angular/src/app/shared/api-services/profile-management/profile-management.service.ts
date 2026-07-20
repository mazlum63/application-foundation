import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { ChangeEmailConfirm } from './models/change-email-confirm';
import { ChangePassword } from './models/change-password';
import { EditProfile } from './models/edit-profile';
import { User } from '@shared/api-services/user-management/models/user';
import { Result, ResultWithValue } from '@shared/models/result';

@Injectable({
  providedIn: 'root',
})
export class ProfileManagementService {
  baseUrl = 'https://localhost:7287/api/Profile/';
  constructor(private httpClient: HttpClient) {}

  logOut() {
    const url = `${this.baseUrl}Logout`;
    return this.httpClient.get(url);
  }

  getMyProfile() {
    const url = `${this.baseUrl}GetMyProfile`;
    return this.httpClient.get<ResultWithValue<User>>(url);
  }

  editProfile(user: Partial<EditProfile>) {
    const url = `${this.baseUrl}EditProfile`;
    return this.httpClient.put<Result>(url, user);
  }

  changePassword(newPassword: Partial<ChangePassword>) {
    const url = `${this.baseUrl}ChangePassword`;

    return this.httpClient.put<Result>(url, newPassword);
  }

  changeEmail(newEmail: string) {
    const url = `${this.baseUrl}ChangeEmail?email=${newEmail}`;
    return this.httpClient.put<Result>(url, newEmail);
  }

  createAuthenticatorKey() {
    const url = `${this.baseUrl}CreateAuthenticatorKey`;
    return this.httpClient.get<ResultWithValue<string>>(url);
  }

  resetAuthenticatorKey() {
    const url = `${this.baseUrl}ResetAuthenticatorKey`;
    return this.httpClient.get<Result>(url);
  }

  getAuthenticatorKey() {
    const url = `${this.baseUrl}GetAuthenticatorKey`;
    return this.httpClient.get<ResultWithValue<string>>(url);
  }

  getRecoveryCodesCount() {
    const url = `${this.baseUrl}GetRecoveryCodesCount`;
    return this.httpClient.get<ResultWithValue<number>>(url);
  }

  resetRecoveryCodes() {
    const url = `${this.baseUrl}ResetRecoveryCodes`;
    return this.httpClient.get<ResultWithValue<string[]>>(url);
  }

  enableAuthenticator(code: string) {
    const url = `${this.baseUrl}EnableAuthenticator?code=${code}`;
    return this.httpClient.put<ResultWithValue<string[]>>(url, {});
  }

  disableAuthenticator() {
    const url = `${this.baseUrl}DisableAuthenticator`;
    return this.httpClient.put<Result>(url, {});
  }

  confirmEmailChange(newEmail: Partial<ChangeEmailConfirm>) {
    const url = `${this.baseUrl}ConfirmEmailChange`;
    return this.httpClient.put<Result>(url, newEmail);
  }

  deleteUser(password: string) {
    const url = `${this.baseUrl}DeleteUser?password=${password}`;
    return this.httpClient.delete<Result>(url);
  }
}
