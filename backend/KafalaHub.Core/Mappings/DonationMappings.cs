using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Mappings
{
    public static class DonationMappings
    {
        public static DonationResponseDto ToDto(this Donation donation)
        {
            return new DonationResponseDto(
                donation.Id,
                donation.Amount,
                "JOD",
                donation.Status.ToString(),
                donation.GatewayReference,
                donation.PaidAt,
                donation.SponsorshipId,
                donation.NeedCategoryId,
                donation.NeedCategory?.Name,
                donation.Sponsorship?.NextDueDate,
                donation.Sponsorship?.Status.ToString()
            );
        }

        public static CreatePaymentResponseDto ToDto(this Donation donation, string approvalUrl)
        {
            return new CreatePaymentResponseDto(
                donation.Id,
                donation.GatewayReference,
                donation.Amount,
                "JOD",
                approvalUrl
            );
        }

        public static Donation ToEntity(this CreateCategoryDonationDto dto, int sponsorId, string gatewayReference)
        {
            return new Donation
            {
                SponsorId = sponsorId,
                SponsorshipId = null,
                NeedCategoryId = dto.NeedCategoryId,
                Amount = dto.Amount,
                Status = DonationStatus.Pending,
                GatewayReference = gatewayReference,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
