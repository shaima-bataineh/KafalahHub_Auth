using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Entities
{
    public class Disbursement
    {
        public int Id { get; set; }
        public int BeneficiaryId { get; set; }
        public Beneficiary Beneficiary { get; set; } = null!;
        public int NeedCategoryId { get; set; }
        public NeedCategory NeedCategory { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Description { get; set; } = "";
        public string InvoiceUrl { get; set; } = "";
        public DisbursementStatus Status { get; set; } = DisbursementStatus.Requested;
        public DisbursementFundingSource? FundingSource { get; set; }
        public string? DecisionReason { get; set; }
        public int RequestedById { get; set; }
        public User RequestedBy { get; set; } = null!;
        public int? DecidedById { get; set; }
        public User? DecidedBy { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime? DecisionAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
