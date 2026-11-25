using KafalaHub.Core.DTOs;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Mvc;

namespace KafalaHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SponsorshipsController(ISponsorshipService sponsorshipService) : ControllerBase
{
    [HttpPost("{sponsorId}")]
    public async Task<IActionResult> CreateRequest(int sponsorId,CreateSponsorshipRequestDto request)
    {
        await sponsorshipService.CreateSponsorshipRequestAsync(sponsorId, request);

        return Ok(new
        {
            message = "Sponsorship request created successfully."
        });
    }

[HttpPut("{sponsorshipId}/approve")]
    public async Task<IActionResult> ApproveRequest(int sponsorshipId)
    {
        await sponsorshipService.ApproveSponsorshipRequestAsync(sponsorshipId);

        return Ok(new
        {
            message = "Sponsorship request approved successfully."
        });
    }

    [HttpPut("{sponsorshipId}/reject")]
    public async Task<IActionResult> RejectRequest(
        int sponsorshipId,
        [FromQuery] string? reason)
    {
        await sponsorshipService.RejectSponsorshipRequestAsync(
            sponsorshipId, reason);

        return Ok(new
        {
            message = "Sponsorship request rejected successfully."
        });
    }

}