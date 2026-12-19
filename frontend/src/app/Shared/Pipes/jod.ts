import { Pipe, PipeTransform } from '@angular/core';

@Pipe({ name: 'jod' })
export class Jod implements PipeTransform {
  private readonly formatter = new Intl.NumberFormat('en-JO', { maximumFractionDigits: 2 });
  transform(amount: number) {
    return this.formatter.format(amount) + ' JOD';
  }
}
