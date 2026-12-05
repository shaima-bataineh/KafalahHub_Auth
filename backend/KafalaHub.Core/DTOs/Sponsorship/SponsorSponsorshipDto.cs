using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.DTOs.Sponsorship;

public record SponsorSponsorshipDto(
    int Id,int BeneficiaryId, string BeneficiaryName, decimal MonthlyAmount, DateTime? NextDueDate,string Status
);