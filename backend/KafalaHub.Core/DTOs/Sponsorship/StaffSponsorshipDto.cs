namespace KafalaHub.Core.DTOs.Sponsorship;

public record StaffSponsorshipDto(
    int Id,
    int BeneficiaryId,
    string BeneficiaryFullName,
    string? BeneficiaryPhoto,
    int SponsorId,
    string SponsorName,
    string SponsorEmail,
    decimal MonthlyAmount,
    string Status,
    DateTime RequestedAt,
    DateTime? StartDate,
    DateTime? NextDueDate,
    DateTime? EndDate,
    string? DecisionReason
);
