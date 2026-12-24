using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Entities
{
    public class NeedCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }

        public string? ImageUrl { get; set; }

        public List<BeneficiaryNeed> BeneficiaryNeeds { get; set; } = new();
    }
}
