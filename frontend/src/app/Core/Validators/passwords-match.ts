import { AbstractControl, ValidationErrors } from '@angular/forms';

/** Group validator: the "password" and "confirm" fields must hold the same text. */
export function passwordsMatch(group: AbstractControl): ValidationErrors | null {
  return group.get('password')?.value === group.get('confirm')?.value ? null : { mismatch: true };
}