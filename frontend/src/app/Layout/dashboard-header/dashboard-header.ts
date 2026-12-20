import { Component, input, output } from '@angular/core';
import { Brand } from '../../Shared/Components/brand/brand';
import { HeaderActions } from '../../Shared/Components/header-actions/header-actions';

@Component({
  selector: 'app-dashboard-header',
  imports: [Brand, HeaderActions],
  templateUrl: './dashboard-header.html',
  styleUrl: './dashboard-header.css',
})
export class DashboardHeader {
  readonly expanded = input.required<boolean>();
  readonly toggle = output<void>();
}