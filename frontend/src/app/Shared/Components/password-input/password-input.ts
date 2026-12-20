import { Component, input, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule } from '@angular/forms';

/** Password field with a show and hide button. Use it for every password input. */
@Component({
  selector: 'app-password-input',
  imports: [ReactiveFormsModule],
  template: `
    <div class="password-field">
      <input
        [id]="inputId()"
        [type]="visible() ? 'text' : 'password'"
        [formControl]="control()"
        [attr.autocomplete]="autocomplete()"
        class="form-control"
        [class.line]="variant() === 'line'"
      />
      <button
        type="button"
        class="toggle-password"
        [attr.aria-label]="visible() ? 'Hide password' : 'Show password'"
        [attr.aria-pressed]="visible()"
        (click)="visible.set(!visible())"
      >
        <i
          class="bi"
          [class.bi-eye]="!visible()"
          [class.bi-eye-slash]="visible()"
          aria-hidden="true"
        ></i>
      </button>
    </div>
  `,
  styleUrl: './password-input.css',
})
export class PasswordInput {
  readonly control = input.required<FormControl<string>>();
  readonly inputId = input.required<string>();
  readonly autocomplete = input('current-password');
  readonly variant = input<'box' | 'line'>('box');
  protected readonly visible = signal(false);
}