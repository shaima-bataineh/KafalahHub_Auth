import { Validators } from '@angular/forms';

/** Digits only, 7 to 15 of them (the international maximum), with an optional + at the start. */
export const PHONE_PATTERN = /^\+?\d{9,15}$/;

export const phoneValidators = [Validators.required, Validators.pattern(PHONE_PATTERN)];

export const PHONE_ERROR = 'Use digits only (9 to 15), with an optional + at the start.';