import { Directive } from '@angular/core';

export const DEFAULT_CATEGORY_IMAGE = 'images/category-default.svg';

@Directive({
  selector: 'img[appImageFallback]',
  host: { '(error)': 'onError($event)' },
})
export class ImageFallback {
  onError(event: Event) {
    const img = event.target as HTMLImageElement;
    if (!img.src.endsWith(DEFAULT_CATEGORY_IMAGE)) img.src = DEFAULT_CATEGORY_IMAGE;
  }
}