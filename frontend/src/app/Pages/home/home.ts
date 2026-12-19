import { Component, DestroyRef, PLATFORM_ID, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { PreviewCatalog } from '../../Core/Services/preview-catalog';
import { Hero } from './hero/hero';
import { Reveal } from '../../Shared/Directive/reveal';
import { isPlatformBrowser } from '@angular/common';
interface Testimonial {
  col: string;
  half?: boolean;
  quote: string;
  image: string;
  name: string;
  role: string;
}

@Component({
  selector: 'app-home',
  imports: [Reveal, RouterLink, Hero],
  templateUrl: './home.html',
  styleUrl: './home.css',
})
export class Home {
  protected readonly causes = inject(PreviewCatalog).categories.slice(0, 3);

  private readonly destroyRef = inject(DestroyRef);
  protected readonly stars = [1, 2, 3, 4, 5];
  protected readonly current = signal(0);
  protected readonly paused = signal(false);

  protected readonly slides: Testimonial[][] = [
    [
      {
        col: 'col-md-6 col-lg-4',
        quote:
          'I could actually see photos of the well being built with my donation. That kind of proof changed how I think about giving.',
        image:
          'https://images.unsplash.com/photo-1633332755192-727a05c4013d?w=100&h=100&fit=crop&auto=format',
        name: 'Rachel Kim',
        role: 'Monthly Donor',
      },
      {
        col: 'col-md-6 col-lg-4',
        quote:
          'Checkout took less than a minute and I had a tax receipt in my inbox before I’d even closed the tab.',
        image:
          'https://images.unsplash.com/photo-1500648767791-00dcc994a43e?w=100&h=100&fit=crop&auto=format',
        name: 'James Okafor',
        role: 'First-Time Donor',
      },
      {
        col: 'col-lg-4 d-none d-lg-block',
        half: true,
        quote:
          'As an NGO partner, the audit process was thorough but fair — it’s clearly what keeps donor trust so high.',
        image:
          'https://images.unsplash.com/photo-1494790108377-be9c29b29330?w=100&h=100&fit=crop&auto=format',
        name: 'Sofia Bianchi',
        role: 'Partner NGO Director',
      },
    ],
    [
      {
        col: 'col-md-6 col-lg-5',
        quote:
          'My workplace giving program matched my donation automatically. KafalaHub made the whole thing effortless.',
        image:
          'https://images.unsplash.com/photo-1544005313-94ddf0286df2?w=100&h=100&fit=crop&auto=format',
        name: 'Tanvi Deshpande',
        role: 'Corporate Donor',
      },
      {
        col: 'col-md-6 col-lg-5',
        quote:
          'The impact updates felt personal, not like a form letter. I’ve since set up a recurring monthly gift.',
        image:
          'https://images.unsplash.com/photo-1560250097-0b93528c311a?w=100&h=100&fit=crop&auto=format',
        name: 'Elliot Novak',
        role: 'Recurring Donor',
      },
    ],
  ];
    private readonly platformId = inject(PLATFORM_ID);
    constructor() {
    if (isPlatformBrowser(this.platformId)) {
      const id = setInterval(() => {
        if (!this.paused()) this.current.set((this.current() + 1) % this.slides.length);
      }, 5000);
      this.destroyRef.onDestroy(() => clearInterval(id));
    }
  }

  protected go(index: number) {
    this.current.set(index);
  }
}