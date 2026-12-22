namespace KafalaHub.Core.DTOs.Sponsorship;

public record SponsorshipRequestDto(
    int Id, int BeneficiaryId,string BeneficiaryName, string? BeneficiaryPhoto, int SponsorId,string SponsorName,string SponsorEmail
    ,decimal MonthlyAmount,
    decimal MonthlyNeed,
    DateTime RequestedAt
);