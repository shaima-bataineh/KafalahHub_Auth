using KafalaHub.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.Entities
{
    public class Beneficiary
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public string FirstName { get; set; } = "";
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; } = "";
        public string City { get; set; } = "";
        public string GuardianName { get; set; } = "";
        public string GuardianPhone { get; set; } = "";
        public string SchoolGrade { get; set; } = "";
        public string Story { get; set; } = "";
        public decimal MonthlyNeed { get; set; }
        public string? PhotoUrl { get; set; }
        public BeneficiaryStatus Status { get; set; } = BeneficiaryStatus.Waiting;
        public int CreatedById { get; set; }
        public User CreatedBy { get; set; } = null!;
        public List<BeneficiaryNeed> BeneficiaryNeeds { get; set; } = new();
        public List<Sponsorship> Sponsorships { get; set; } = new();
        public List<Disbursement> Disbursements { get; set; } = new();
    }
}
