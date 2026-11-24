using KafalaHub.Core.DTOs;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Mvc;

namespace KafalaHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SponsorshipsController(
    ISponsorshipService sponsorshipService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateRequest(
        CreateSponsorshipRequestDto request)
    {
        int sponsorId = 1; // ID for testing

        await sponsorshipService.CreateSponsorshipRequestAsync(sponsorId, request);

        return Ok(new
        {
            message = "Sponsorship request created successfully."
        });
    }
}
