
import { Gender,BeneficiaryStatus, DonationStatus, SponsorshipStatus } from "./beneficiary-enums";

// Public fields only. Keep any future staff response in a separate model.
export interface PublicChild {
  id: number;
  firstName: string;
  age: number;
  city: string;
  story: string;
  photoUrl: string | null;
  status: BeneficiaryStatus;
}

// this data display in Admin dashboard
export interface Beneficiary {
  id: number;
  fullName:string;
  firstName:string;
  dateOfBirth: string;
  gender: Gender;
  city: string;
  guardianName: string;
  guardianPhone: string;
  schoolGrade: string;
  story: string;
  monthlyNeed: number;
  needCategories: BeneficiaryNeedCategory[];
  status: BeneficiaryStatus;
  photoUrl: string | null;
}

// Need categories included in Beneficiary list
export interface BeneficiaryNeedCategory {
  id: number;
  name: string;
}

export interface NeedCategoryResponse {
  id: number;
  name: string;
  description: string | null;
}
// Request to create a beneficiary
export interface CreateBeneficiaryRequest {
  fullName: string;
  firstName: string;
  dateOfBirth: string;
  gender: Gender;
  city: string;
  guardianName: string;
  guardianPhone: string;
  schoolGrade: string;
  story: string;
  monthlyNeed: number;
  needCategoryIds: number[];
}

// Request to partially update a beneficiary
export interface UpdateBeneficiaryRequest {
  fullName?: string;
  firstName?: string;
  dateOfBirth?: string;
  gender?: Gender;
  city?: string;
  guardianName?: string;
  guardianPhone?: string;
  schoolGrade?: string;
  story?: string;
  monthlyNeed?: number;
  needCategoryIds?: number[];
}
export interface CreateBeneficiaryResponse {
  id: number;
  fullName: string;
  firstName: string;
  dateOfBirth: string;
  gender: Gender;
  city: string;
  guardianName: string;
  guardianPhone: string;
  schoolGrade: string;
  story: string;
  monthlyNeed: number;
  needCategoryIds: number[];
  status: BeneficiaryStatus;
  photoUrl: string | null;
}
// Request to update beneficiary status
export interface UpdateBeneficiaryStatusRequest {
  status: BeneficiaryStatus;
}

//details public + sttaf
export interface PublicBeneficiaryDetails {
  id: number;
  firstName: string;
  age: number;
  city: string;
  story: string;
  photoUrl: string | null;
  monthlyNeed: number;
  needs: NeedCategoryResponse[];
}

export interface BeneficiaryStaffDetails {
  id: number;
  fullName: string;
  age: number;
  city: string;
  story: string;
  photoUrl: string | null;
  monthlyNeed: number;
  status: BeneficiaryStatus;
  needs: NeedCategoryResponse[];
}

export interface BeneficiaryHistory {
  beneficiaryId: number;
  sponsorships: SponsorshipHistory[];
}

export interface SponsorshipHistory {
  id: number;
  sponsorId: number;
  monthlyAmount: number;
  status: SponsorshipStatus;
  requestedAt: string;
  decisionAt: string | null;
  decisionReason: string | null;
  startDate: string | null;
  nextDueDate: string | null;
  endDate: string | null;
  donations: DonationHistory[];
}

export interface DonationHistory {
  id: number;
  amount: number;
  status: DonationStatus;
  gateWayReference: string | null;
  paidAt: string | null;
  createdAt: string;
}