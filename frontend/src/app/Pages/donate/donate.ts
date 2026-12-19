import { Component, inject, input, computed, linkedSignal } from '@angular/core';
import { ReactiveFormsModule, FormControl, Validators } from '@angular/forms';
import { PreviewCatalog } from '../../Core/Services/preview-catalog';
import { Reveal } from '../../Shared/Directive/reveal';

@Component({
  selector: 'app-donate',
  imports: [Reveal, ReactiveFormsModule],
  templateUrl: './donate.html',
  styleUrl: './donate.css',
})
export class Donate {
  readonly category = input<string>();
  protected readonly categories = inject(PreviewCatalog).categories;
  protected readonly selectedId = linkedSignal(
    () =>
      this.categories.find((c) => String(c.id) === this.category())?.id ?? this.categories[0].id,
  );
  protected readonly selected = computed(() =>
    this.categories.find((c) => c.id === this.selectedId())!,
  );
  protected readonly amount = new FormControl<number | null>(null, [
    Validators.required,
    Validators.min(0.01),
  ]);
}
