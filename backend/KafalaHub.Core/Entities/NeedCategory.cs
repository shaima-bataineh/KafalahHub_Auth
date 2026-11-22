using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Enums
{
    public class NeedCategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? Description { get; set; }
        public List<Beneficiary> Beneficiaries { get; set; } = new();
    }
}
