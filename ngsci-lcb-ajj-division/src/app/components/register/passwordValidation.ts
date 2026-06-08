import { AbstractControl, ValidationErrors } from '@angular/forms';

export const passwordValidators = [
  (control: AbstractControl): ValidationErrors | null =>
    control.value?.length >= 8 ? null : { minLength: true },

  (control: AbstractControl): ValidationErrors | null =>
    /[A-Z]/.test(control.value) ? null : { majuscule: true },

  (control: AbstractControl): ValidationErrors | null =>
    /[a-z]/.test(control.value) ? null : { minuscule: true },

  (control: AbstractControl): ValidationErrors | null =>
    /[0-9]/.test(control.value) ? null : { chiffre: true },

  (control: AbstractControl): ValidationErrors | null =>
    /[$@!%*?&]/.test(control.value) ? null : { special: true },
];