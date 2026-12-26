export type DisbursementStatus = 'Requested' | 'Approved' | 'Rejected' | 'Paid';
export type DisbursementFundingSource = 'Sponsorship' | 'NeedCategory';

export interface ApproveDisbursementDto {
  fundingSource: DisbursementFundingSource;
}

export interface RejectDisbursementDto {
  reason: string;
}

export interface CreateDisbursementDto {
  beneficiaryId: number;
  needCategoryId: number;
  amount: number;
  description: string;
  invoice: File;
}

export interface UpdateDisbursementDto {
  beneficiaryId: number;
  needCategoryId: number;
  amount: number;
  description: string;
  invoice?: File | null;
}

export interface DisbursementDto {
  id: number;
  beneficiaryId: number;
  beneficiaryName: string;
  needCategoryId: number;
  needCategoryName: string;
  beneficiaryNeedCategories: string[];
  isWithinBeneficiaryNeeds: boolean;
  amount: number;
  description: string;
  invoiceUrl: string | null;
  status: DisbursementStatus | string;
  fundingSource: string | null;
  requestedById: number;
  requestedByName: string;
  decidedById: number | null;
  decidedByName: string | null;
  decisionReason: string | null;
  createdAt: string;
  decisionAt: string | null;
  paidAt: string | null;
}

export interface BeneficiaryFinancialSummaryDto {
  beneficiaryId: number;
  beneficiaryName: string;
  isWithinBeneficiaryNeeds: boolean;
  beneficiaryRegisteredNeeds: string[];
  totalSponsorshipReceived: number;
  totalSpentFromSponsorship: number;
  availableSponsorshipBalance: number;
  requestedCategoryId: number;
  requestedCategoryName: string;
  totalCategoryReceived: number;
  totalSpentFromCategory: number;
  availableCategoryBalance: number;
}

// TODO: انقل هذول الـ interfaces بعد ما شذى تنشئ ملفات Beneficiaries و NeedCategories
export interface BeneficiaryLookupDto {
  id: number;
  fullName: string;
}

export interface SponsorDisbursementItemDto {
  id: number;
  amount: number;
  purpose: string;
  paidAt: string;
  fundingSource: DisbursementFundingSource | string;
}

export interface ChildDisbursementsForSponsorDto {
  totalFromSponsorship: number;
  totalFromCategories: number;
  grandTotal: number;
  sponsorshipDisbursements: SponsorDisbursementItemDto[];
  categoryDisbursements: SponsorDisbursementItemDto[];
}
