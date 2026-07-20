export interface UserRegister {
    nameSurname: {
      name: string;
      surname: string;
    };
    userName: string;
    email: string;
    passwordGroup: {
      password: string;
      confirmPassword: string;
    };
  }
  