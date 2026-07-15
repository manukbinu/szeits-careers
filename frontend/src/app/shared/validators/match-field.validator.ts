import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

/** Attach to the confirmation field, e.g. confirmPassword.addValidators(matchField('password')). */
export function matchField(otherControlName: string): ValidatorFn {
  return (control: AbstractControl): ValidationErrors | null => {
    const otherValue = control.parent?.get(otherControlName)?.value;
    if (otherValue === undefined) return null;
    return control.value === otherValue ? null : { mismatch: true };
  };
}
