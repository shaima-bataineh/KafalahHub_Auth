import { isPlatformBrowser } from '@angular/common';
import { Component, DestroyRef, PLATFORM_ID, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { NeedCategoryService } from '../../Core/Services/need-category';
import { NeedCategory } from '../../Models/need-category';
import { PreviewCatalog } from '../../Core/Services/preview-catalog';
import { ImageFallback } from '../../Shared/Directive/image-fallback';
import { Reveal } from '../../Shared/Directive/reveal';
import { CategoryImagePipe } from '../../Shared/Pipes/category-image';
import { Hero } from './hero/hero';

const SLIDE_INTERVAL_MS = 4000;

@Component({
  selector: 'app-home',
  imports: [Reveal, RouterLink, Hero, CategoryImagePipe, ImageFallback],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  private readonly needCategoryService = inject(NeedCategoryService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly platformId = inject(PLATFORM_ID);

  protected readonly causes = signal<NeedCategory[]>([]);
  protected readonly loadingCauses = signal(true);
  protected readonly causesError = signal(false);
  private readonly catalog = inject(PreviewCatalog);
  protected readonly slides = this.catalog.testimonialSlides;
  protected readonly stars = [1, 2, 3, 4, 5];
  protected readonly current = signal(0);
  protected readonly paused = signal(false);

  constructor() {
    // Timers and API calls run only in the browser, never during server rendering.
    if (isPlatformBrowser(this.platformId)) {
      const id = setInterval(() => {
        if (!this.paused()) this.next();
      }, SLIDE_INTERVAL_MS);
      this.destroyRef.onDestroy(() => clearInterval(id));

      this.loadCauses();
    }
  }

  protected loadCauses() {
    this.loadingCauses.set(true);
    this.causesError.set(false);

    this.needCategoryService.getAll().subscribe({
      next: (data) => {
        this.causes.set(data.slice(0, 3));
        this.loadingCauses.set(false);
      },
      error: (err) => {
        console.error('Error loading need categories:', err);
        this.causesError.set(true);
        this.loadingCauses.set(false);
      },
    });
  }

  protected go(index: number) {
    this.current.set(index);
  }

  private next() {
    this.current.set((this.current() + 1) % this.slides.length);
  }
}