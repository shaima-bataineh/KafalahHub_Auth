using KafalaHub.Core.DTOs.Dashboard;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Service;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.infra.Service
{
    public class DashboardService(IDashboardRepository repository) : IDashboardService
    {
        public async Task<DashboardKpiDto> GetKpisAsync()
        {
            var (monthStart, monthEnd) = CurrentMonthUtc();

            var active = await repository.CountActiveSponsorshipsAsync();
            var waiting = await repository.CountWaitingBeneficiariesAsync();
            var donationsThisMonth = await repository.SumPaidAsync(monthStart, monthEnd);

            var open = await repository.CountActiveOrPausedSponsorshipsAsync();
            var paid = await repository.CountActiveOrPausedSponsorshipsPaidAsync(monthStart, monthEnd);
            var rate = open == 0 ? 0m : Math.Round(paid * 100m / open, 1);

            return new DashboardKpiDto(active, waiting, donationsThisMonth, rate);
        }

        public async Task<SponsorDashboardDto> GetSponsorDashboardAsync(int sponsorId)
        {
            if (sponsorId <= 0)
                throw new ArgumentException("SponsorId must be greater than zero.");

            var now = DateTime.UtcNow;
            var yearStart = new DateTime(now.Year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            var yearEnd = yearStart.AddYears(1);

            var totalGiven = await repository.SumPaidBySponsorAsync(sponsorId);
            var active = await repository.CountActiveSponsorshipsBySponsorAsync(sponsorId);
            var paymentsThisYear = await repository.CountPaidBySponsorAsync(sponsorId, yearStart, yearEnd);

            return new SponsorDashboardDto(totalGiven, active, paymentsThisYear);
        }

        private static (DateTime Start, DateTime End) CurrentMonthUtc()
        {
            var now = DateTime.UtcNow;
            var start = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);
            return (start, start.AddMonths(1));
        }
    }
}
