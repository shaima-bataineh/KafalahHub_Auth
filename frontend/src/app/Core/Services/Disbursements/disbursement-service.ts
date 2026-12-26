import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../../environments/environment';
import {
  ApproveDisbursementDto,
  BeneficiaryFinancialSummaryDto,
  BeneficiaryLookupDto,
  ChildDisbursementsForSponsorDto,
  CreateDisbursementDto,
  DisbursementDto,
  RejectDisbursementDto,
  UpdateDisbursementDto,
} from '../../../Models/disbursement';
import { PaginatedResponse } from '../../../Models/PaginatedResponse';

@Injectable({
  providedIn: 'root',
})
export class DisbursementService {
  private readonly baseUrl = `${environment.apiUrl}/Disbursements`;
  private readonly http = inject(HttpClient);

  getDisbursements(pageNumber: number = 1, pageSize: number = 10, status?: string) {
    const params: Record<string, string | number> = { pageNumber, pageSize };
    if (status) {
      params['status'] = status;
    }

    return this.http.get<PaginatedResponse<DisbursementDto>>(this.baseUrl, { params });
  }

  getDisbursementById(id: number) {
    return this.http.get<DisbursementDto>(`${this.baseUrl}/${id}`);
  }

  getFinancialSummary(beneficiaryId: number, needCategoryId: number) {
    return this.http.get<BeneficiaryFinancialSummaryDto>(`${this.baseUrl}/financial-summary`, {
      params: { beneficiaryId, needCategoryId },
    });
  }
  getDisbursementBenifiById(id: number) {
    return this.http.get<ChildDisbursementsForSponsorDto>(`${this.baseUrl}/beneficiary/${id}/sponsor/paid`);
  }

  approveDisbursement(id: number, dto: ApproveDisbursementDto) {
    return this.http.put<DisbursementDto>(`${this.baseUrl}/${id}/approve`, dto);
  }

  rejectDisbursement(id: number, dto: RejectDisbursementDto) {
    return this.http.put<DisbursementDto>(`${this.baseUrl}/${id}/reject`, dto);
  }

  markAsPaid(id: number) {
    return this.http.put<DisbursementDto>(`${this.baseUrl}/${id}/pay`, {});
  }

  deleteDisbursement(id: number) {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  createDisbursement(dto: CreateDisbursementDto) {
    return this.http.post<DisbursementDto>(this.baseUrl, this.toFormData(dto));
  }

  updateDisbursement(id: number, dto: UpdateDisbursementDto) {
    return this.http.put<DisbursementDto>(`${this.baseUrl}/${id}`, this.toFormData(dto));
  }

  private toFormData(dto: CreateDisbursementDto | UpdateDisbursementDto): FormData {
    const formData = new FormData();
    formData.append('BeneficiaryId', String(dto.beneficiaryId));
    formData.append('NeedCategoryId', String(dto.needCategoryId));
    formData.append('Amount', String(dto.amount));
    formData.append('Description', dto.description);
    if (dto.invoice) {
      formData.append('Invoice', dto.invoice, dto.invoice.name);
    }
    return formData;
  }

  // TODO: انقل هذول الفنكشنين بعد ما شذى تنشئ ملفات الـ Services لـ Beneficiaries و NeedCategories
  getBeneficiariesLookup() {
    return this.http.get<BeneficiaryLookupDto[]>(`${environment.apiUrl}/Beneficiaries/lookup`);
  }

  // getNeedCategories() {
  //   return this.http.get<NeedCategoryDto[]>(`${environment.apiUrl}/NeedCategories`);
  // }
}
