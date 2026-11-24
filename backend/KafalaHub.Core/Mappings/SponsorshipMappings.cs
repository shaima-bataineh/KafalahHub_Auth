using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using KafalaHub.Core.Enums;
namespace KafalaHub.Core.Mappings
{
    public static class SponsorshipMappings
    {
        public static Sponsorship ToEntity(
            this CreateSponsorshipRequestDto dto,
            int sponsorId) => new()
            {
                BeneficiaryId = dto.BeneficiaryId,
                MonthlyAmount = dto.MonthlyAmount,
                SponsorId = sponsorId,
                Status = SponsorshipStatus.Requested,
                RequestedAt = DateTime.UtcNow
            };
    }
}
