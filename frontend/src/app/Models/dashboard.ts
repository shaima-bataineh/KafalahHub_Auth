/** FR-26. Amounts are JOD, collectionRate is already a percentage (0–100). */
export interface DashboardKpis {
  activeSponsorships: number;
  childrenWaiting: number;
  donationsThisMonth: number;
  collectionRate: number;
}

export interface SponsorDashboardKpis {
  totalGiven: number;
  activeSponsorships: number;
  paymentsThisYear: number;
}

export interface MonthlyDonation {
  /** API month key in UTC, e.g. 2026-12. */
  month: string;
  total: number;
}

export interface CategoryDonation {
  needCategoryId: number;
  categoryName: string;
  total: number;
}
