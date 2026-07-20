import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { UserCreateEdit } from './models/user-create-edit';
import { User, UsersData } from './models/user';
import { Result, ResultWithValue } from '@shared/models/result';

@Injectable({
  providedIn: 'root',
})
export class UserManagementService {
  baseUrl = 'https://localhost:7287/api/UserManagement/';

  constructor(private httpClient: HttpClient) {}

  createUser(user: UserCreateEdit) {
    const url = `${this.baseUrl}CreateUser`;
    return this.httpClient.post<Result>(url, user);
  }
  getUsers(pageNumber: number, takeCount: number, searchTerm?: string) {
    const url = `${
      this.baseUrl
    }GetUsers?PageNumber=${pageNumber}&TakeCount=${takeCount}&searchTerm=${
      searchTerm ? searchTerm : ''
    }`;
    return this.httpClient.get<ResultWithValue<UsersData>>(url);
  }

  getUser(userId: string) {
    const url = `${this.baseUrl}GetUser?userId=${userId}`;
    return this.httpClient.get<ResultWithValue<User>>(url);
  }

  editUser(userId: string, user: Partial<UserCreateEdit>) {
    const url = `${this.baseUrl}ChangeUser?userId=${userId}`;
    return this.httpClient.put<Result>(url, user);
  }

  deleteUser(userId: string) {
    const url = `${this.baseUrl}DeleteUser?userId=${userId}`;
    return this.httpClient.delete<Result>(url);
  }

  isUserActive(user: User): boolean {
    if (user?.lockoutEnd) {
      const lockoutEndDate = user.lockoutEnd;
      const date = new Date(lockoutEndDate);
      const nowTime = new Date(Date.now());
      if (date > nowTime) {
        return false;
      } else {
        return true;
      }
    } else {
      return false;
    }
  }
}
