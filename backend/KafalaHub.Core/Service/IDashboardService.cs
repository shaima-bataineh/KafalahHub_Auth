using KafalaHub.Core.DTOs.Dashboard;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Service
{
    public interface IDashboardService
    {
        Task<DashboardKpiDto> GetKpisAsync();
        Task<SponsorDashboardDto> GetSponsorDashboardAsync(int sponsorId);
        Task<List<MonthlyDonationDto>> GetMonthlyDonationsAsync();
        Task<List<CategoryDonationDto>> GetDonationsByCategoryAsync();
    }
}
