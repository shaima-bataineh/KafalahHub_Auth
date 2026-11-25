using FluentValidation;
using KafalaHub.Core.DTOs;
using KafalaHub.Core.Payments;
using Microsoft.AspNetCore.Mvc;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Sponsor")]
    public class PaymentsController(
        IPaymentService paymentService,
        IValidator<CreateCategoryDonationDto> donationValidator) : ControllerBase
    {
        [HttpPost("sponsorships/{sponsorshipId:int}/pay")]
        public async Task<ActionResult<CreatePaymentResponseDto>> CreateSponsorshipPaymentAsync(
            int sponsorshipId,
          int sponsorId)
        {
            var result = await paymentService.CreateSponsorshipPaymentAsync(sponsorshipId, sponsorId);
            return Ok(result);
        }


        [HttpPost("{orderId}/capture")]
        public async Task<ActionResult<DonationResponseDto>> Capture(
            string orderId,
 int sponsorId)
        {
            var result = await paymentService.CapturePaymentAsync(orderId, sponsorId);
            return Ok(result);
        }
    }

}
