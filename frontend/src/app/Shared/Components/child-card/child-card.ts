import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PublicChild } from '../../../Models/beneficiary';

@Component({
  selector: 'app-child-card',
  imports: [RouterLink],
  templateUrl: './child-card.html',
  styleUrl: './child-card.css',
})
export class ChildCard {
  readonly child = input.required<PublicChild>();
}
