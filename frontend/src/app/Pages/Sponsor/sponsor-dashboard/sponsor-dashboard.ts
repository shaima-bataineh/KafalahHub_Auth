import { Component, inject } from '@angular/core';
import { rxResource } from '@angular/core/rxjs-interop';
import { apiErrorMessage } from '../../../Core/Utils/api-error';
import { DashboardService } from '../../../Core/Services/dashboard.service';
import { StatCard } from '../../../Shared/Components/stat-card/stat-card';

@Component({
  selector: 'app-sponsor-dashboard',
  imports: [StatCard],
  templateUrl: './sponsor-dashboard.html',
  styleUrl: './sponsor-dashboard.css',
})
export class SponsorDashboard {
  private readonly api = inject(DashboardService);
  protected readonly stats = rxResource({ stream: () => this.api.sponsor() });
  protected readonly errorMessage = apiErrorMessage;
}
