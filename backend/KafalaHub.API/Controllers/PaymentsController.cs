using FluentValidation;
using KafalaHub.Core.DTOs;
using KafalaHub.Core.Payments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Sponsor")]
    public class PaymentsController(IPaymentService paymentService, IValidator<CreateCategoryDonationDto> donationValidator) : ControllerBase
    {
        [HttpPost("sponsorships/{sponsorshipId:int}/pay")]
        public async Task<ActionResult<CreatePaymentResponseDto>> CreateSponsorshipPaymentAsync(int sponsorshipId)
        {

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var sponsorId) || sponsorId <= 0)
                return Unauthorized("Invalid or missing user identifier in token.");
            var result = await paymentService.CreateSponsorshipPaymentAsync(sponsorshipId, sponsorId);
            return Ok(result);
        }

        [HttpPost("donations")]
        public async Task<ActionResult<CreatePaymentResponseDto>> CreateCategoryDonationAsync([FromBody] CreateCategoryDonationDto dto)
        {

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var sponsorId) || sponsorId <= 0)
                return Unauthorized("Invalid or missing user identifier in token.");
            var validationResult = await donationValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors.Select(e => e.ErrorMessage));

            var result = await paymentService.CreateCategoryDonationAsync(dto, sponsorId);
            return Ok(result);
        }

        [HttpPost("{orderId}/capture")]
        public async Task<ActionResult<DonationResponseDto>> Capture(string orderId)
        {

            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out var sponsorId) || sponsorId <= 0)
                return Unauthorized("Invalid or missing user identifier in token.");
            var result = await paymentService.CapturePaymentAsync(orderId, sponsorId);
            return Ok(result);
        }



    }

}
