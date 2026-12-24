export interface SponsorSponsorship {  
  id: number;
  beneficiaryId: number;
  beneficiaryName: string;
  monthlyAmount: number;
  nextDueDate: string | null;
  status: string;
}
