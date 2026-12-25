export interface SponsorshipRequest {
  id: number;
  beneficiaryId: number;
  beneficiaryName: string;
  beneficiaryPhoto: string | null;
  sponsorId: number;
  sponsorName: string;
  sponsorEmail: string;
  monthlyAmount: number;
  monthlyNeed: number;
  requestedAt: string;
}
