using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Repository
{
    public interface IDashboardRepository
    {
        // staff
        Task<int> CountActiveSponsorshipsAsync();
        Task<int> CountWaitingBeneficiariesAsync();
        Task<decimal> SumPaidAsync(DateTime fromUtc, DateTime toUtc);
        Task<int> CountActiveOrPausedSponsorshipsAsync();
        Task<int> CountActiveOrPausedSponsorshipsPaidAsync(DateTime fromUtc, DateTime toUtc);

        // sponsor
        Task<decimal> SumPaidBySponsorAsync(int sponsorId);
        Task<int> CountActiveSponsorshipsBySponsorAsync(int sponsorId);
        Task<int> CountPaidBySponsorAsync(int sponsorId, DateTime fromUtc, DateTime toUtc);
        // charts
        Task<List<(int Year, int Month, decimal Total)>> GetPaidTotalsByMonthAsync(DateTime fromUtc, DateTime toUtc);
        Task<List<(int NeedCategoryId, string CategoryName, decimal Total)>> GetPaidTotalsByCategoryAsync(DateTime fromUtc, DateTime toUtc);
    }
}
