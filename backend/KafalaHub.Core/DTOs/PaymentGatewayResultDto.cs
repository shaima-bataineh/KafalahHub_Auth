using KafalaHub.Core.Enums;

namespace KafalaHub.Core.DTOs
{
    public record CreateOrderResultDto(string OrderId, string ApprovalLink);
    public record CreatePaymentResponseDto(int PaymentId,
string OrderId,
decimal Amount,
string Currency,
string ApprovalUrl);

    public record DonationResponseDto(
        int Id,
        decimal Amount,
        string Currency,
        string Status,
        string GatewayReference,
        DateTime? PaidAt,
        int? SponsorshipId,
        int? NeedCategoryId,
        string? NeedCategoryName,
        DateTime? NextDueDate,
        string? SponsorshipStatus
    );
    public record CreateCategoryDonationDto(
 int NeedCategoryId,
 decimal Amount
);

    public class DonationQueryDto
    {
        public DonationStatus? Status { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public record SponsorDonationHistoryItemDto(
        int Id,
        string Type,
        decimal Amount,
        string Currency,
        string Status,
        string GatewayReference,
        DateTime CreatedAt,
        DateTime? PaidAt,
        int? SponsorshipId,
        int? BeneficiaryId,
        string? BeneficiaryFirstName,
        int? NeedCategoryId,
        string? NeedCategoryName,
        bool CanDownloadReceipt
    );

    public class StaffDonationQueryDto
    {
        public DonationStatus? Status { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? NeedCategoryId { get; set; }
        public int? SponsorId { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public record StaffDonationListItemDto(
        int Id,
        string Type,
        int SponsorId,
        string SponsorName,
        string SponsorEmail,
        decimal Amount,
        string Currency,
        string Status,
        string GatewayReference,
        DateTime CreatedAt,
        DateTime? PaidAt,
        int? SponsorshipId,
        int? BeneficiaryId,
        string? BeneficiaryFullName,
        int? NeedCategoryId,
        string? NeedCategoryName
    );
    public record SponsorshipDonationItemDto(
    int Id,
    int SponsorshipId,
    decimal Amount,
    string Currency,
    string Status,
    string GatewayReference,
    DateTime CreatedAt,
    DateTime? PaidAt,
    bool CanDownloadReceipt
);
}
