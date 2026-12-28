import { Component, inject,computed,signal } from '@angular/core';
import { BeneficiaryService } from '../../../Core/Services/beneficiary';
import { switchMap } from 'rxjs';
import { toObservable, toSignal } from '@angular/core/rxjs-interop';
import { ChildCard } from '../../../Shared/Components/child-card/child-card';
import { Pagination } from '../../../Shared/Components/pagination/pagination';
@Component({
  imports: [ChildCard,Pagination],
  selector: 'app-browse-children',
  styleUrl: './browse-children.css',
  templateUrl: './browse-children.html',
})
export class BrowseChildren {
  private readonly beneficiaryService = inject(BeneficiaryService);

  protected readonly page = signal(1);
private readonly pageSize = 3;

private readonly beneficiaries = toSignal(
  toObservable(this.page).pipe(
    switchMap(page =>
      this.beneficiaryService.getPublicBeneficiaries(page, this.pageSize)
    )
  ),
  { initialValue: null }
);

protected readonly visibleChildren = computed(
  () => this.beneficiaries()?.items ?? []
);

protected readonly totalPages = computed(
  () => this.beneficiaries()?.totalPages ?? 0
);
}
