import { Pipe, PipeTransform } from '@angular/core';
import { environment } from '../../../environments/environment';
import { NeedCategory } from '../../Models/need-category';

const API_ORIGIN = environment.apiUrl.replace(/\/api\/?$/, '');

@Pipe({ name: 'categoryImage' })
export class CategoryImagePipe implements PipeTransform {
  transform(category: Pick<NeedCategory, 'name' | 'imageUrl'>): string {
    if (category.imageUrl) return `${API_ORIGIN}${category.imageUrl}`;
    return `images/${category.name.toLowerCase()}.webp`;
  }
}