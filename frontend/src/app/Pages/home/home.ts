import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PreviewCatalog } from '../../Core/Services/preview-catalog';
import { Hero } from './hero/hero';
import { Reveal } from '../../Shared/Directive/reveal';

@Component({
  selector: 'app-home',
  imports: [Reveal, RouterLink, Hero],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  protected readonly causes = inject(PreviewCatalog).categories.slice(0, 3);
}
