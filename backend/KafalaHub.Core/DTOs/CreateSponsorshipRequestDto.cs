using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.DTOs
{
    public class CreateSponsorshipRequestDto
    {
        public int BeneficiaryId { get; set; }
        public decimal MonthlyAmount { get; set; }
    }
}
