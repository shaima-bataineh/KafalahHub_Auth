using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.DTOs.Dashboard
{
    public record DashboardKpiDto(
    int ActiveSponsorships,
    int ChildrenWaiting,
    decimal DonationsThisMonth,
    decimal CollectionRate);   

    public record SponsorDashboardDto(
        decimal TotalGiven,
        int ActiveSponsorships,
        int PaymentsThisYear);
}
