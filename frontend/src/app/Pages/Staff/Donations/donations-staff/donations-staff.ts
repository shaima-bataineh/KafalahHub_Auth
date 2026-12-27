import { CurrencyPipe, DatePipe } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { DonationService } from '../../../../Core/Services/Donations/donation-service';
import { NeedCategoryService } from '../../../../Core/Services/need-category';
import { StaffDonationListItemDto } from '../../../../Models/donation';
import { NeedCategory } from '../../../../Models/need-category';
import { PaginationControls } from '../../../../Shared/Components/pagination-controls/pagination-controls';
import { Pagination } from '../../../../Shared/Directive/pagination';

@Component({
  imports: [CurrencyPipe, DatePipe, PaginationControls, FormsModule],
  selector: 'app-donations-staff',
  styleUrl: './donations-staff.css',
  templateUrl: './donations-staff.html',
})
export class DonationsStaff extends Pagination<StaffDonationListItemDto> implements OnInit {
  private donationService = inject(DonationService);
  private needCategoryService = inject(NeedCategoryService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  needCategories = signal<NeedCategory[]>([]);
  dateError = signal('');

  status: string = this.route.snapshot.queryParamMap.get('status') || '';
  needCategoryId: number | null =
    Number(this.route.snapshot.queryParamMap.get('needCategoryId')) || null;
  fromDate: string = this.route.snapshot.queryParamMap.get('fromDate') || '';
  toDate: string = this.route.snapshot.queryParamMap.get('toDate') || '';

  override ngOnInit(): void {
    this.loadNeedCategories();
    super.ngOnInit();
  }

  loadNeedCategories() {
    this.needCategoryService.getAll().subscribe({
      next: (response) => {
        this.needCategories.set(response);
      },
      error: (error) => {
        console.error('Failed to load need categories:', error);
      },
    });
  }

  getData(page: number, size: number) {
    return this.donationService.getAllDonations(page, size, {
      status: this.status,
      fromDate: this.fromDate,
      toDate: this.toDate,
      needCategoryId: this.needCategoryId,
    });
  }

  applyFilters() {
    if (this.fromDate && this.toDate && this.fromDate > this.toDate) {
      this.dateError.set('From Date cannot be later than To Date.');
      return;
    }

    this.dateError.set('');

    const queryParams: Record<string, string | number> = {};
    if (this.status) queryParams['status'] = this.status;
    if (this.needCategoryId) queryParams['needCategoryId'] = this.needCategoryId;
    if (this.fromDate) queryParams['fromDate'] = this.fromDate;
    if (this.toDate) queryParams['toDate'] = this.toDate;

    this.router.navigate([], {
      relativeTo: this.route,
      queryParams,
    });
    this.currentPage.set(1);
    this.loadItem();
  }

  hasActiveFilters(): boolean {
    return Boolean(this.status || this.needCategoryId || this.fromDate || this.toDate);
  }

  clearFilters() {
    this.status = '';
    this.needCategoryId = null;
    this.fromDate = '';
    this.toDate = '';
    this.applyFilters();
  }
}
