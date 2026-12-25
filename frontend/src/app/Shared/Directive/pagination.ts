import { Directive, OnInit, signal } from '@angular/core';
import { finalize, Observable } from 'rxjs';
import { PaginatedResponse } from '../../Models/PaginatedResponse';

@Directive({
  selector: '[appPagination]',
})
export abstract class Pagination<T> implements OnInit {
  items = signal<T[]>([]);
  currentPage = signal(1);
  pageSize = signal(12);
  totalCount = signal(0);
  totalPage = signal(0);

  ngOnInit(): void {
    this.loadItem();
  }

  abstract getData(page: number, size: number): Observable<PaginatedResponse<T>>;
  loading = signal(false);
  error = signal('');

  loadItem() {
    console.log('current page ' + this.currentPage());
    this.loading.set(true);
    this.error.set('');
    this.getData(this.currentPage(), this.pageSize())
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (data) => {
          this.items.set(data.items);
          this.currentPage.set(data.pageNumber);
          this.totalCount.set(data.totalCount);
          this.totalPage.set(data.totalPages);
          console.log(data + "sssssssssss");
        },  
        error: (error) => {
          console.error('Failed to load items:', error);
          this.error.set('Failed to load items');
        },
      });
  }

  previousPage(): void {
    if (this.currentPage() > 1) {
      this.currentPage.update((page) => page - 1);
      this.loadItem();
    }
  }

  nextPage(): void {
    if (this.currentPage() < this.totalPage()) {
      this.currentPage.update((page) => page + 1);
      this.loadItem();
    }
  }
}
