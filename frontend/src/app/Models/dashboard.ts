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
