import { Injectable, signal } from '@angular/core';
import { User } from '@shared/api-services/user-management/models/user';

@Injectable({
  providedIn: 'root',
})
export class CurrentUserService {
  currentUser = signal<User>(null);

  setCurrentUser(user: User) {
    this.currentUser.set(user);
  }
}
