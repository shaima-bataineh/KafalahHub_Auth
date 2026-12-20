import {
  Component,
  ElementRef,
  afterRenderEffect,
  computed,
  inject,
  input,
  signal,
  viewChild,
} from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { map } from 'rxjs';
import {
  BarController,
  BarElement,
  CategoryScale,
  Chart,
  Filler,
  LinearScale,
  LineController,
  LineElement,
  PointElement,
  Tooltip,
} from 'chart.js';
import { DashboardService } from '../../../../Core/Services/dashboard.service';
import { apiErrorMessage } from '../../../../Core/Utils/api-error';
import { Jod } from '../../../../Shared/Pipes/jod';

Chart.register(
  BarController,
  BarElement,
  CategoryScale,
  Filler,
  LinearScale,
  LineController,
  LineElement,
  PointElement,
  Tooltip,
);

interface DataPoint {
  label: string;
  total: number;
}

const money = new Intl.NumberFormat('en', { maximumFractionDigits: 2 });
const month = new Intl.DateTimeFormat('en', { month: 'short', year: 'numeric', timeZone: 'UTC' });

@Component({
  selector: 'app-donation-chart',
  imports: [Jod],
  templateUrl: './donation-chart.html',
  styleUrl: './donation-chart.css',
})
export class DonationChart {
  protected readonly Math = Math;
  readonly kind = input.required<'monthly' | 'categories'>();
  private readonly api = inject(DashboardService);
  private readonly canvas = viewChild<ElementRef<HTMLCanvasElement>>('canvas');
  protected readonly monthly = computed(() => this.kind() === 'monthly');
  protected readonly title = computed(() =>
    this.monthly() ? 'Monthly donations' : 'Giving by category',
  );
  protected readonly year = new Date().getUTCFullYear();
  protected readonly showTable = signal(false);
  protected readonly errorMessage = apiErrorMessage;
  protected readonly series = rxResource({
    params: () => this.kind(),
    stream: ({ params }) =>
      params === 'monthly'
        ? this.api.monthly().pipe(
            map((rows) =>
              rows.map(({ month: key, total }) => ({
                label: month.format(new Date(key + '-01T00:00:00Z')),
                total,
              })),
            ),
          )
        : this.api.byCategory().pipe(
            map((rows) =>
              rows.map(({ categoryName, total }) => ({
                label: categoryName,
                total,
              })),
            ),
          ),
  });
  protected readonly points = computed(() => (this.series.hasValue() ? this.series.value() : []));
  protected readonly hasDonations = computed(() => this.points().some((p) => p.total > 0));

  constructor() {
    afterRenderEffect((cleanup) => {
      const canvas = this.canvas()?.nativeElement;
      if (!canvas || typeof CanvasRenderingContext2D === 'undefined') return;
      const context = canvas.getContext('2d');
      if (!context) return;
      const chart = this.draw(context, this.points());
      cleanup(() => chart.destroy());
    });
  }

  private draw(ctx: CanvasRenderingContext2D, rows: DataPoint[]) {
    const line = this.monthly();
    const shade = ctx.createLinearGradient(0, 0, 0, ctx.canvas.clientHeight);
    shade.addColorStop(0, 'rgba(12, 163, 118, .25)');
    shade.addColorStop(1, 'rgba(12, 163, 118, 0)');
    const values = rows.map((row) => row.total);
    const labels = rows.map((row) => (line ? row.label.slice(0, 3) : row.label));
    const ticks = { color: '#50657d', font: { family: 'Nunito Sans Variable', size: 12 } };
    const amounts = {
      beginAtZero: true,
      border: { display: false },
      grid: { color: '#ebf0f4' },
      ticks: { ...ticks, maxTicksLimit: 5 },
    };
    const names = {
      border: { display: false },
      grid: { display: false },
      ticks: {
        ...ticks,
        autoSkip: false,
        maxRotation: 0,
        callback: (_: string | number, index: number) => {
          const label = labels[index];
          return label.length > 16 ? label.slice(0, 15) + '…' : label;
        },
      },
    };

    return new Chart(ctx, {
      type: line ? 'line' : 'bar',
      data: {
        labels,
        datasets: [
          line
            ? {
                type: 'line',
                data: values,
                borderColor: '#09845f',
                borderWidth: 3,
                fill: true,
                backgroundColor: shade,
                tension: 0.32,
                cubicInterpolationMode: 'monotone',
                pointRadius: 4,
                pointHoverRadius: 6,
                pointBackgroundColor: '#fff',
              }
            : {
                type: 'bar',
                data: values,
                maxBarThickness: 22,
                borderRadius: 6,
                backgroundColor: ['#168768', '#5a83dd', '#edae4c', '#9675ce', '#65bcb2'],
              },
        ],
      },
      options: {
        responsive: true,
        maintainAspectRatio: false,
        animation: window.matchMedia('(prefers-reduced-motion: reduce)').matches
          ? false
          : { duration: 450 },
        indexAxis: line ? 'x' : 'y',
        interaction: { mode: 'index', intersect: false, axis: line ? 'x' : 'y' },
        scales: { x: line ? names : amounts, y: line ? amounts : names },
        plugins: {
          tooltip: {
            displayColors: false,
            padding: 12,
            backgroundColor: '#162a42',
            callbacks: {
              title: (items) => rows[items[0].dataIndex].label,
              label: (item) => money.format(values[item.dataIndex]) + ' JOD',
            },
          },
        },
      },
    });
  }
}
