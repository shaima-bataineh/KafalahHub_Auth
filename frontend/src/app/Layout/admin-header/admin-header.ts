import { Component, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { Brand } from '../../Shared/Components/brand/brand';

@Component({
  selector: 'app-admin-header',
  imports: [RouterLink, Brand],
  templateUrl: './admin-header.html',
  styleUrl: './admin-header.css',
})
export class AdminHeader {
  readonly expanded = input.required<boolean>();
  readonly toggle = output<void>();
}
