import { Component, inject, computed } from '@angular/core';
import { RouterLink } from '@angular/router';
import { ReactiveFormsModule, FormControl } from '@angular/forms';
import { toSignal } from '@angular/core/rxjs-interop';
import { PreviewCatalog } from '../../../Core/Services/preview-catalog';
import { Jod } from '../../../Shared/Pipes/jod';

@Component({
  selector: 'app-beneficiaries',
  imports: [RouterLink, Jod, ReactiveFormsModule],
  templateUrl: './beneficiaries.html',
  styleUrl: './beneficiaries.css',
})
export class Beneficiaries {
  protected readonly search = new FormControl('', { nonNullable: true });
  private readonly query = toSignal(this.search.valueChanges, { initialValue: '' });
  private readonly children = inject(PreviewCatalog).children;
  protected readonly filtered = computed(() => {
    const term = this.query().trim().toLowerCase();
    return this.children.filter(
      (c) => c.firstName.toLowerCase().includes(term) || c.city.toLowerCase().includes(term),
    );
  });
}
