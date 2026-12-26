import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PublicChild } from '../../../Models/beneficiary';
import { environment } from '../../../../environments/environment';
@Component({
  selector: 'app-child-card',
  imports: [RouterLink],
  templateUrl: './child-card.html',
  styleUrl: './child-card.css',
})
export class ChildCard {
  protected readonly apiBaseUrl = environment.apiUrl.replace('/api', '');
  readonly child = input.required<PublicChild>();
}
