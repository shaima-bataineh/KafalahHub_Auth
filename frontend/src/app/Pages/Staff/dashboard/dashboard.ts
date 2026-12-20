import { Component, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { DashboardService } from '../../../Core/Services/dashboard.service';
import { StatCard } from '../../../Shared/Components/stat-card/stat-card';

import { DonationChart } from './donation-chart/donation-chart';

@Component({
  selector: 'app-dashboard',
  imports: [StatCard, DonationChart],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.css',
})
export class Dashboard {
  private readonly api = inject(DashboardService);
  protected readonly reportingMonth = new Intl.DateTimeFormat('en', {
    month: 'long',
    year: 'numeric',
    timeZone: 'UTC',
  }).format(new Date());
  protected readonly errorMessage = apiErrorMessage;
  protected readonly stats = rxResource({ stream: () => this.api.staff() });
}
