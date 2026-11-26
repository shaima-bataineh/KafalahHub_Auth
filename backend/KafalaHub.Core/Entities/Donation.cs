using System;
using System.Collections.Generic;
using System.Text;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Entities
{
    public class Donation
    {
        public int Id { get; set; }
        public int SponsorId { get; set; }
        public User Sponsor { get; set; } = null!;
        public int? SponsorshipId { get; set; }
        public Sponsorship? Sponsorship { get; set; }
        public int? NeedCategoryId { get; set; }
        public NeedCategory? NeedCategory { get; set; }
        public decimal Amount { get; set; }
        public DonationStatus Status { get; set; } = DonationStatus.Pending;
        public string? GatewayReference { get; set; } 
        public DateTime? PaidAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
