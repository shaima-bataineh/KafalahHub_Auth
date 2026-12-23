import { Component, computed, input } from '@angular/core';

const formatter = new Intl.NumberFormat('en', { maximumFractionDigits: 2 });

@Component({
  selector: 'app-stat-card',
  templateUrl: './stat-card.html',
  styleUrl: './stat-card.css',
})
export class StatCard {
  readonly label = input.required<string>();
  readonly value = input.required<number>();
  protected readonly amount = computed(() => formatter.format(this.value()));
  readonly icon = input.required<string>();
  readonly color = input<'green' | 'orange' | 'blue' | 'violet'>('green');
  readonly unit = input<'JOD' | '%' | ''>('');
}
