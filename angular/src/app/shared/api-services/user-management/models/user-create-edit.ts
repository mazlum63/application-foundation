export interface UserCreateEdit {
  username: string;
  password: string;
  name: string;
  surname: string;
  email: string;
  phone: string;
  isActive: boolean;
  lockoutEnabled: boolean;
  userRoles: [];
}
