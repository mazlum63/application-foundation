import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

export const IsPasswordStrongValidator: ValidatorFn = (
  control: AbstractControl
): ValidationErrors | null => {
  const value = control.value;

  if (!value) {
    return null;
  }

  const hasUpperCase = /[A-Z]+/.test(value);
  const hasLowerCase = /[a-z]+/.test(value);
  const hasNumeric = /[0-9]+/.test(value);
  const hasEpic = /[-_.%#*]+/.test(value);

  const passwordValid = hasUpperCase && hasLowerCase && hasNumeric && hasEpic;

  return !passwordValid ? { isPasswordStrong: true } : null;
};
