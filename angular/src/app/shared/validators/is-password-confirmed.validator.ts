import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export const IsPasswordConfirmedValidator: ValidatorFn = (
  control: AbstractControl
): ValidationErrors | null => {
  const password = control.get('password');
  const confimPassword = control.get('confirmPassword');


  if (password && confimPassword && password.value !== confimPassword.value) {
    return { isPasswordConfirmed: true };
  } else {
    return null;
  }
};
