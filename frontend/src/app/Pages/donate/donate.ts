import { Component, computed, inject, input, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { NeedCategoryService } from '../../Core/Services/need-category';
import { NeedCategory } from '../../Models/need-category';
import { Reveal } from '../../Shared/Directive/reveal';

@Component({
  selector: 'app-donate',
  imports: [Reveal, ReactiveFormsModule],
  templateUrl: './donate.html',
  styleUrl: './donate.css',
})
export class Donate {
  readonly category = input<string>();
  private readonly needCategoryService = inject(NeedCategoryService);
  protected readonly categories = signal<NeedCategory[]>([]);

  protected readonly selectedId = signal<number | null>(null);

  protected readonly selected = computed(() =>
    this.categories().find((c) => c.id === this.selectedId()) ?? null
  );

  constructor() {
    this.needCategoryService.getAll().subscribe({
      next: (data) => {
        this.categories.set(data);

        const categoryFromUrl = data.find(
          (c) => String(c.id) === this.category()
        );

        this.selectedId.set(categoryFromUrl?.id ?? data[0]?.id ?? null);
      },
      error: (err) => {
        console.error('Error loading need categories:', err);
      },
    });
  }
  protected readonly amount = new FormControl<number | null>(null, [
    Validators.required,
    Validators.min(0.01),
  ]);
}
