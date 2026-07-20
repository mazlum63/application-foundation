export interface ChangePassword {
  currentPassword: string;
  passwordGroup: {
    password: string;
    confirmPassword: string;
  };
}
