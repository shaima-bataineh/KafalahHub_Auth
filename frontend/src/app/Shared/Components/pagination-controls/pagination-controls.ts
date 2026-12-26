import { Component, input, output } from '@angular/core';

@Component({
  imports: [],
  selector: 'app-pagination-controls',
  styleUrl: './pagination-controls.css',
  templateUrl: './pagination-controls.html',
})
export class PaginationControls {

  label = input('Items');
  totalCount = input.required<number>();
  currentPage = input.required<number>();
  totalPages = input.required<number>();
  loading = input(false);

  previous = output<void>();
  next = output<void>();
}
