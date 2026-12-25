import { Component, inject, linkedSignal, computed } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { toObservable } from '@angular/core/rxjs-interop';
import { combineLatest, switchMap } from 'rxjs';
import { ChildCard } from '../../Shared/Components/child-card/child-card';
import { Pagination } from '../../Shared/Components/pagination/pagination';
import { Reveal } from '../../Shared/Directive/reveal';
import { BeneficiaryService } from '../../Core/Services/beneficiary';

@Component({
  selector: 'app-children',
  imports: [Reveal, ChildCard, Pagination],
  templateUrl: './children.html',
  styleUrl: './children.css',
})
export class Children {
  private readonly beneficiaryService = inject(BeneficiaryService);

  protected readonly page = linkedSignal(() => 1);
  private readonly pageSize = 3;

  private readonly beneficiaries = toSignal(
    toObservable(this.page).pipe(
      switchMap(page =>
        this.beneficiaryService.getPublicBeneficiaries(
          page,
          this.pageSize
        )
      )
    ),
    { initialValue: null }
  );

  protected readonly visible = computed(
    () => this.beneficiaries()?.items ?? []
  );

  protected readonly totalPages = computed(
    () => this.beneficiaries()?.totalPages ?? 0
  );
}