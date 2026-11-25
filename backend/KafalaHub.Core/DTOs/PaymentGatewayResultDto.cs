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
}
