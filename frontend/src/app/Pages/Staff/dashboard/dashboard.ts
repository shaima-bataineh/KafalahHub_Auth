import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PreviewCatalog } from '../../../Core/Services/preview-catalog';
import { Jod } from '../../../Shared/Pipes/jod';

@Component({
  selector: 'app-dashboard',
  imports: [RouterLink, Jod],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard {
  protected readonly waiting = inject(PreviewCatalog).children;
  protected readonly months = [
    { name: 'Jul', total: 1450 },
    { name: 'Aug', total: 2100 },
    { name: 'Sep', total: 1750 },
    { name: 'Oct', total: 2500 },
    { name: 'Nov', total: 2250 },
    { name: 'Dec', total: 2850 },
  ];
  protected readonly categories = [
    { name: 'Education', total: 4800 },
    { name: 'Health', total: 3600 },
    { name: 'Food', total: 2400 },
    { name: 'Clothing', total: 1200 },
    { name: 'Housing', total: 900 },
  ];
  protected readonly latest = this.months[this.months.length - 1];
  protected readonly largestCategory = Math.max(...this.categories.map((c) => c.total));
  protected readonly points = this.months
    .map((month, index) => index * 100 + ',' + (180 - month.total / 20))
    .join(' ');
}
