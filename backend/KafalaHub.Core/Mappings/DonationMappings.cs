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

        public static SponsorDonationHistoryItemDto ToHistoryItemDto(this Donation donation)
        {
            var type = donation.SponsorshipId.HasValue ? "Sponsorship" : "NeedCategory";

            return new SponsorDonationHistoryItemDto(
                Id: donation.Id,
                Type: type,
                Amount: donation.Amount,
                Currency: "JOD",
                Status: donation.Status.ToString(),
                GatewayReference: donation.GatewayReference,
                CreatedAt: donation.CreatedAt,
                PaidAt: donation.PaidAt,
                SponsorshipId: donation.SponsorshipId,
                BeneficiaryId: donation.Sponsorship?.BeneficiaryId,
                BeneficiaryFirstName: donation.Sponsorship?.Beneficiary?.FirstName,
                NeedCategoryId: donation.NeedCategoryId,
                NeedCategoryName: donation.NeedCategory?.Name,
                CanDownloadReceipt: donation.Status == DonationStatus.Paid
            );
        }

        public static StaffDonationListItemDto ToStaffListItemDto(this Donation donation)
        {
            var type = donation.SponsorshipId.HasValue ? "Sponsorship" : "NeedCategory";

            return new StaffDonationListItemDto(
                Id: donation.Id,
                Type: type,
                SponsorId: donation.SponsorId,
                SponsorName: donation.Sponsor?.FullName ?? string.Empty,
                SponsorEmail: donation.Sponsor?.Email ?? string.Empty,
                Amount: donation.Amount,
                Currency: "JOD",
                Status: donation.Status.ToString(),
                GatewayReference: donation.GatewayReference,
                CreatedAt: donation.CreatedAt,
                PaidAt: donation.PaidAt,
                SponsorshipId: donation.SponsorshipId,
                BeneficiaryId: donation.Sponsorship?.BeneficiaryId,
                BeneficiaryFullName: donation.Sponsorship?.Beneficiary?.FullName,
                NeedCategoryId: donation.NeedCategoryId,
                NeedCategoryName: donation.NeedCategory?.Name
            );
        }
        public static SponsorshipDonationItemDto ToSponsorshipDonationItemDto(this Donation donation)
        {
            return new SponsorshipDonationItemDto(
                Id: donation.Id,
                SponsorshipId: donation.SponsorshipId!.Value,
                Amount: donation.Amount,
                Currency: "JOD",
                Status: donation.Status.ToString(),
                GatewayReference: donation.GatewayReference,
                CreatedAt: donation.CreatedAt,
                PaidAt: donation.PaidAt,
                CanDownloadReceipt: donation.Status == DonationStatus.Paid
            );
        }
        public static DonationReceiptDto ToReceiptDto(this Donation donation)
        {
            var paidAtUtc = donation.PaidAt ?? donation.CreatedAt;
            var receiptNumber = $"KH-{paidAtUtc:yyyy}-{donation.Id:D6}";

            var isSponsorship = donation.SponsorshipId.HasValue;
            var donationType = isSponsorship ? "Monthly Sponsorship" : "One-Time Category Donation";
            var targetLabel = isSponsorship ? "Sponsored Child" : "Need Category";
            var targetValue = isSponsorship
                ? donation.Sponsorship?.Beneficiary?.FirstName ?? $"Sponsorship #{donation.SponsorshipId}"
                : donation.NeedCategory?.Name ?? "General Need";

            return new DonationReceiptDto(
                DonationId: donation.Id,
                ReceiptNumber: receiptNumber,
                SponsorName: donation.Sponsor?.FullName ?? string.Empty,
                SponsorEmail: donation.Sponsor?.Email ?? string.Empty,
                DonationType: donationType,
                TargetLabel: targetLabel,
                TargetValue: targetValue,
                Amount: donation.Amount,
                Currency: "JOD",
                GatewayReference: donation.GatewayReference,
                PaidAtUtc: paidAtUtc
            );
        }
    }
}
