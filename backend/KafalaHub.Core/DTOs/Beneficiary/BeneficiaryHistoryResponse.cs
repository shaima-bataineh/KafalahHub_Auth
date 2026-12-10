using KafalaHub.Core.Enums;

namespace KafalaHub.Core.DTOs.Beneficiary
{
    public record BeneficiaryHistoryResponse(int BeneficiaryId, List<SponsorshipHistoryResponse> Sponsorships);

    public record SponsorshipHistoryResponse(
        int Id,
        int SponsorId,
        decimal MonthlyAmount,
        SponsorshipStatus Status,
        DateTime RequestedAt,
        DateTime? DecisionAt,
        string? DecisionReason,
        DateTime? StartDate,
        DateTime? NextDueDate,
        DateTime? EndDate,
        List<DonationHistoryResponse> Donations);

    public record DonationHistoryResponse(
        int Id,
        decimal Amount,
        DonationStatus Status,
        string? GateWayReference,
        DateTime? PaidAt,
        DateTime CreatedAt
        );
}
