using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class DonationsController(IDonationService donationService) : ControllerBase
    {
        [HttpGet("my")]
        [Authorize(Roles = "Sponsor")]
        public async Task<ActionResult<PagedResultDto<SponsorDonationHistoryItemDto>>> GetMyDonations([FromQuery] DonationQueryDto query)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var sponsorId) || sponsorId <= 0)
                return Unauthorized("Invalid or missing user identifier in token.");

            var result = await donationService.GetMyDonationsAsync(sponsorId, query);
            return Ok(result);
        }

        [HttpGet]
        [Authorize(Roles = "CaseOfficer,Admin")]
        public async Task<ActionResult<PagedResultDto<StaffDonationListItemDto>>> GetAllDonations([FromQuery] StaffDonationQueryDto query)
        {
            var result = await donationService.GetAllDonationsForStaffAsync(query);
            return Ok(result);
        }

        [HttpGet("sponsorship/{sponsorshipId:int}")]
        [Authorize]
        public async Task<ActionResult<PagedResultDto<SponsorshipDonationItemDto>>> GetBySponsorshipId(int sponsorshipId,[FromQuery] DonationQueryDto query)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var roleClaim = User.FindFirstValue(ClaimTypes.Role);

            if (!int.TryParse(userIdClaim, out var currentUserId) || currentUserId <= 0 || string.IsNullOrWhiteSpace(roleClaim))
                return Unauthorized("Invalid or missing user claims in token.");

            var result = await donationService.GetBySponsorshipIdAsync(sponsorshipId, currentUserId, roleClaim, query);

            return Ok(result);
        }
        [HttpGet("{id:int}/receipt")]
        [Authorize(Roles = "Sponsor")]
        public async Task<IActionResult> DownloadReceipt(int id)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var sponsorId) || sponsorId <= 0)
                return Unauthorized("Invalid or missing user identifier in token.");

            var pdfFile = await donationService.GetDonationReceiptAsync(id, sponsorId);
            return File(pdfFile.Content, "application/pdf", pdfFile.FileName);
        }
    }


}
