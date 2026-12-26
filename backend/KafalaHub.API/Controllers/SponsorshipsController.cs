using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.DTOs.Sponsorship;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KafalaHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SponsorshipsController(ISponsorshipService sponsorshipService) : ControllerBase
{
    [HttpPost]
    [Authorize(Roles = "Sponsor")]
    public async Task<IActionResult> CreateRequest(CreateSponsorshipRequestDto request)
    {
        var sponsorId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        await sponsorshipService.CreateSponsorshipRequestAsync(sponsorId, request);

        return StatusCode(StatusCodes.Status201Created, new
        {
            message = "Sponsorship request created successfully."
        });
    }


    [HttpGet]
    [Authorize(Roles = "Admin,CaseOfficer")]
    public async Task<ActionResult<PagedResultDto<StaffSponsorshipDto>>> GetAllSponsorships(
        [FromQuery] SponsorshipStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var sponsorships = await sponsorshipService.GetAllSponsorshipsAsync(status, pageNumber, pageSize);
        return Ok(sponsorships);
    }



    [HttpGet("my-sponsorships")]
    [Authorize(Roles = "Sponsor")]
    public async Task<IActionResult> GetMySponsorships(
     [FromQuery] SponsorshipStatus? status)
    {
        var sponsorId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var sponsorships = await sponsorshipService.GetSponsorshipsBySponsorIdAsync(
            sponsorId, status);

        return Ok(sponsorships);
    }
    [HttpPut("{sponsorshipId}/approve")]
    [Authorize(Roles = "CaseOfficer,Admin")]
    public async Task<IActionResult> ApproveRequest(int sponsorshipId)
    {
        await sponsorshipService.ApproveSponsorshipRequestAsync(sponsorshipId);

        return Ok(new
        {
            message = "Sponsorship request approved successfully."
        });
    }

    [HttpPut("{sponsorshipId}/reject")]
    [Authorize(Roles = "CaseOfficer,Admin")]
    public async Task<IActionResult> RejectRequest(
       int sponsorshipId,
       [FromBody] RejectSponsorshipRequestDto request)
    {
        await sponsorshipService.RejectSponsorshipRequestAsync(
            sponsorshipId, request.Reason);

        return Ok(new
        {
            message = "Sponsorship request rejected successfully."
        });
    }
    [HttpPut("{sponsorshipId}/end")]
    [Authorize(Roles = "Sponsor,CaseOfficer")]
    public async Task<IActionResult> EndSponsorship(int sponsorshipId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var isCaseOfficer = User.IsInRole("CaseOfficer");

        await sponsorshipService.EndSponsorshipAsync(userId, sponsorshipId, isCaseOfficer
        );

        return Ok(new
        {
            message = "Sponsorship ended successfully."
        });
    }
    [HttpGet("requests")]
    [Authorize(Roles = "Admin,CaseOfficer")]
    public async Task<IActionResult> GetSponsorshipRequests()
    {
        var requests = await sponsorshipService.GetSponsorshipRequestsAsync();
        return Ok(requests);
    }
}
