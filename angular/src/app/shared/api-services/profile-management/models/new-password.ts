export interface NewPassword {
  token: string;
  email: string;
  passwordGroup: {
    password: string;
    confirmPassword: string;
  };
}
