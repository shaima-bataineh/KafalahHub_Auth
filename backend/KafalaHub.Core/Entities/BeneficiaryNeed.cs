using KafalaHub.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Entities
{
    public class BeneficiaryNeed
    {
        public int BeneficiaryId { get; set; }
        public Beneficiary Beneficiary { get; set; } = null!;
        public int NeedCategoryId { get; set; }
        public NeedCategory NeedCategory { get; set; } = null!;
    }
}
