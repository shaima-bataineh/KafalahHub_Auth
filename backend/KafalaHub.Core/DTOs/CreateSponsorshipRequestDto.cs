using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.DTOs
{
    public record CreateSponsorshipRequestDto( int BeneficiaryId,decimal MonthlyAmount);
}
