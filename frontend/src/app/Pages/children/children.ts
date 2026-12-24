import { Component, computed, inject, linkedSignal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { PreviewCatalog } from '../../Core/Services/preview-catalog';
import { ChildCard } from '../../Shared/Components/child-card/child-card';
import { Pagination } from '../../Shared/Components/pagination/pagination';
import { Reveal } from '../../Shared/Directive/reveal';

@Component({
  selector: 'app-children',
  imports: [Reveal, ChildCard, Pagination, ReactiveFormsModule],
  templateUrl: './children.html',
  styleUrl: './children.css',
})
export class Children {
  private readonly catalog = inject(PreviewCatalog);
  protected readonly cities = [...new Set(this.catalog.children.map((child) => child.city))];
  protected readonly city = new FormControl('', { nonNullable: true });
  private readonly selectedCity = toSignal(this.city.valueChanges, { initialValue: '' });
  protected readonly page = linkedSignal({ source: this.selectedCity, computation: () => 1 });
  private readonly pageSize = 3;
  private readonly filtered = computed(() =>
    this.catalog.children.filter(
      (child) => !this.selectedCity() || child.city === this.selectedCity(),
    ),
  );
  protected readonly totalPages = computed(() => Math.ceil(this.filtered().length / this.pageSize));
  protected readonly visible = computed(() => {
    const start = (this.page() - 1) * this.pageSize;
    return this.filtered().slice(start, start + this.pageSize);
  });
}
