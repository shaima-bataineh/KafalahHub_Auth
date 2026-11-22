using System;
using System.Collections.Generic;
using System.Text;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Entities
{
    public class Sponsorship
    {
        public int Id { get; set; }
        public int BeneficiaryId { get; set; }
        public Beneficiary Beneficiary { get; set; } = null!;
        public int SponsorId { get; set; }
        public User Sponsor { get; set; } = null!;
        public decimal MonthlyAmount { get; set; }
        public SponsorshipStatus Status { get; set; } = SponsorshipStatus.Requested;
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DecisionAt { get; set; }
        public string? DecisionReason { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? NextDueDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<Donation> Donations { get; set; } = new();
    }
}
