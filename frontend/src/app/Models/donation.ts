


export interface SponsorDonationHistoryItemDto {

  id: number;
  type: string;
  amount: number;
  currency: string;
  status: string;
  gatewayReference: string;
  createdAt: Date;
  paidAt: Date | null;
  sponsorshipId: number | null;
  beneficiaryId: number | null;
  beneficiaryFirstName: string | null;
  needCategoryId: number | null;
  needCategoryName: string | null;
  canDownloadReceipt: boolean;
}

export interface StaffDonationListItemDto {
  id: number;
  type: string;
  sponsorId: number;
  sponsorName: string;
  sponsorEmail: string;
  amount: number;
  currency: string;
  status: string;
  gatewayReference: string;
  createdAt: string;
  paidAt: string | null;
  sponsorshipId: number | null;
  beneficiaryId: number | null;
  beneficiaryFullName: string | null;
  needCategoryId: number | null;
  needCategoryName: string | null;
}

export interface StaffDonationFilters {
  status?: string;
  fromDate?: string;
  toDate?: string;
  needCategoryId?: number | null;
  sponsorId?: number | null;
}

export interface SponsorshipDonationItemDto {
  id: number;
  sponsorshipId: number;
  amount: number;
  currency: string;
  status: string;
  gatewayReference: string;
  createdAt: string;
  paidAt: string | null;
  canDownloadReceipt: boolean;
}