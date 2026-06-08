import { AbstractControl, ValidationErrors, ValidatorFn } from "@angular/forms";

export function passwordVerification(): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const password = control.get('password');
    const passwordCheck = control.get('passwordCheck');
    if (!password?.value || !passwordCheck?.value) {
      return null;
    }
    const estValide = passwordCheck.value.includes(password.value);

    if (!estValide) {
      passwordCheck.setErrors({ ...passwordCheck.errors, passwordVerification: true });
    }
    return estValide ? null : { passwordVerification: true };
  };
}