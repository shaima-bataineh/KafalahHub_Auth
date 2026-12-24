import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { DonationService } from '../../../Core/Services/Donations/donation-service';
import { SponsorDonationHistoryItemDto } from '../../../Models/donation';
import { PaginationControls } from '../../../Shared/Components/pagination-controls/pagination-controls';
import { Pagination } from '../../../Shared/Directive/pagination';

@Component({
  imports: [CurrencyPipe, DatePipe, PaginationControls, FormsModule
  ],
  selector: 'app-my-donations',
  styleUrl: './my-donations.css',
  templateUrl: './my-donations.html',
})
export class MyDonations extends Pagination<SponsorDonationHistoryItemDto> {

  private dontationService = inject(DonationService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  status: string = this.route.snapshot.queryParamMap.get('status') || '';


  getData(page: number, size: number) {
    return this.dontationService.getMyDonations(page, size, this.status);
  }
  filterByStatus(selectedStauts: string) {
    this.status = selectedStauts;
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: selectedStauts ? { status: selectedStauts } : {},
    });
    this.currentPage.set(1);
    this.loadItem();
  }

  downloadReceipt(id: number) {
    this.dontationService.getSponserReceipt(id).subscribe({
      next: (blob) => {
        const url = URL.createObjectURL(blob);
        const link = document.createElement('a');
        link.href = url;
        link.download = `KafalaHub-Receipt-${id}.pdf`;
        link.click();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
      },
      error: (err) => {
        console.error('Failed to download receipt:', err);
      },
    });
  }
}
