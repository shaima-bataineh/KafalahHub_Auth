using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Sponsorship;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Mappings
{
    public static class SponsorshipMappings
    {
        public static Sponsorship ToEntity(
            this CreateSponsorshipRequestDto dto,
            int sponsorId) => new()
            {
                BeneficiaryId = dto.BeneficiaryId, MonthlyAmount = dto.MonthlyAmount,SponsorId = sponsorId, Status = SponsorshipStatus.Requested, RequestedAt = DateTime.UtcNow
            };

        public static SponsorSponsorshipDto ToDto(this Sponsorship sponsorship)
        {
            return new SponsorSponsorshipDto(
                sponsorship.Id, sponsorship.BeneficiaryId,sponsorship.Beneficiary.FirstName, sponsorship.MonthlyAmount,sponsorship.NextDueDate, sponsorship.Status.ToString()
            );
        }
    }
}