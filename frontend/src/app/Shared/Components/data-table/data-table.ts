import { Component, input } from '@angular/core';
import { RouterLink } from '@angular/router';

export interface TableColumn {
  key: string;
  label: string;
}
@Component({
  imports: [RouterLink],
  selector: 'app-data-table',
  styleUrl: './data-table.css',
  templateUrl: './data-table.html',
})
export class DataTable {
  columns =input.required<TableColumn[]>();
  data = input<any[]>([]);
    detailsRoute = input<string | null>(null);

  
}
