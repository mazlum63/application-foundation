export interface UsersData {
  totalCount: number;
  items: User[];
}

export interface User {
  email: string;
  id: string;
  lockoutEnabled: boolean;
  lockoutEnd: string;
  name: string;
  phoneNumber: string;
  surname: string;
  userName: string;
  roles: string[];
  emailConfirmed: boolean;
  phoneNumberConfirmed: boolean;
  twoFactorEnabled: boolean;
  accessFailedCount: number;
  concurrencyStamp: string;
}
