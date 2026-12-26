export interface SponsorSponsorship {  
  id: number;
  beneficiaryId: number;
  beneficiaryName: string;
  monthlyAmount: number;
  nextDueDate: string | null;
  status: string;
}

export interface StaffSponsorship {
  id: number;
  beneficiaryId: number;
  beneficiaryFullName: string;
  beneficiaryPhoto: string | null;
  sponsorId: number;
  sponsorName: string;
  sponsorEmail: string;
  monthlyAmount: number;
  status: string;
  requestedAt: string;
  startDate: string | null;
  nextDueDate: string | null;
  endDate: string | null;
  decisionReason: string | null;
}
