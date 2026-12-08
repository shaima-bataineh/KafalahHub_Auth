using KafalaHub.Core.DTOs.Reports;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController(IReportService reportService) : ControllerBase
    {
        [HttpGet("donations")]
        [Authorize(Roles = "Admin,CaseOfficer")]
        public async Task<IActionResult> GetDonationsReport([FromQuery] DonationsReportRequest request)
        {
            var pdf = await reportService.GenerateDonationsReportAsync(request);
            return File(pdf, "application/pdf",
                $"donations-report-{request.From:yyyyMMdd}-{request.To:yyyyMMdd}.pdf");
        }
    }
}
