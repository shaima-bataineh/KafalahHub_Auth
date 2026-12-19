import { Component, inject, input, computed } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PreviewCatalog } from '../../Core/Services/preview-catalog';
import { Jod } from '../../Shared/Pipes/jod';
import { NotFound } from '../not-found/not-found';
import { Reveal } from '../../Shared/Directive/reveal';

@Component({
  selector: 'app-child-details',
  imports: [Reveal, RouterLink, Jod, NotFound],
  templateUrl: './child-details.html',
  styleUrl: './child-details.css',
})
export class ChildDetails {
  readonly id = input.required<string>();
  private readonly catalog = inject(PreviewCatalog);
  protected readonly child = computed(() => this.catalog.findChild(this.id()));
}
