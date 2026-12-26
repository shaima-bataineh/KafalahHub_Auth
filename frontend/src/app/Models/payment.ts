export interface CreatePaymentResponseDto {
  paymentId: number;
  orderId: string;
  amount: number;
  currency: string;
  approvalUrl: string;
}

export interface CreateCategoryDonationDto {
  needCategoryId: number;
  amount: number;
}

export interface DonationResponseDto {
  id: number;
  amount: number;
  currency: string;
  status: string;
  gatewayReference: string;
  paidAt: string | null;
  sponsorshipId: number | null;
  needCategoryId: number | null;
  needCategoryName: string | null;
  nextDueDate: string | null;
  sponsorshipStatus: string | null;
}
