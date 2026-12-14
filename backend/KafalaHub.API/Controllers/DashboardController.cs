using KafalaHub.Core.DTOs.Dashboard;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController(IDashboardService dashboardService) : ControllerBase
    {
        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<ActionResult<DashboardKpiDto>> GetKpis() =>
            Ok(await dashboardService.GetKpisAsync());

        [HttpGet("my")]
        [Authorize(Roles = "Sponsor")]
        public async Task<ActionResult<SponsorDashboardDto>> GetMyDashboard() =>
            Ok(await dashboardService.GetSponsorDashboardAsync(CurrentUserId));

        [HttpGet("charts/monthly")]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<ActionResult<List<MonthlyDonationDto>>> GetMonthlyDonations() =>
            Ok(await dashboardService.GetMonthlyDonationsAsync());

        [HttpGet("charts/by-category")]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<ActionResult<List<CategoryDonationDto>>> GetDonationsByCategory() =>
            Ok(await dashboardService.GetDonationsByCategoryAsync());
    }
}
