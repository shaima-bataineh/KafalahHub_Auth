using KafalaHub.Core.DTOs;

namespace KafalaHub.Core.Payments
{
    public interface IPaymentService
    {

        Task<CreatePaymentResponseDto> CreateSponsorshipPaymentAsync(int sponsorshipId, int sponsorId);
        Task<CreatePaymentResponseDto> CreateCategoryDonationAsync(int needCategoryId, decimal amount, int sponsorId);

        Task<DonationResponseDto> CapturePaymentAsync(string orderId, int sponsorId);

    }
}
