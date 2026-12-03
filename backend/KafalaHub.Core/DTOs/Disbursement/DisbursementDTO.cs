using KafalaHub.Core.Enums;

namespace KafalaHub.Core.DTOs.Disbursement
{
    public record UpdateDisbursementDto(
    int BeneficiaryId,
    int NeedCategoryId,
    decimal Amount,
    string Description,
    FileUploadDto? Invoice
);
    public record FileUploadDto(Stream Content, string FileName, string ContentType, long Length);
    public record CreateDisbursementDto(int BeneficiaryId, int NeedCategoryId, decimal Amount, string Description, FileUploadDto Invoice);

    public record ApproveDisbursementDto(DisbursementFundingSource FundingSource);

    public record RejectDisbursementDto(string Reason);
    public record DisbursementResponseDto(int Id,
           int BeneficiaryId,
           string BeneficiaryName,
           int NeedCategoryId,
           string NeedCategoryName,
           List<string> BeneficiaryNeedCategories,
    bool IsWithinBeneficiaryNeeds,
           decimal Amount,
           string Description,
           string InvoiceUrl,
           string Status,
           string? FundingSource,
           int RequestedById,
           string RequestedByName,
           int? DecidedById,
           string? DecidedByName,
           string? DecisionReason,
           DateTime CreatedAt,
           DateTime? DecisionAt,
           DateTime? PaidAt
       );

    public record BeneficiaryFinancialSummaryDto(
        int BeneficiaryId,
        string BeneficiaryName,
    bool IsWithinBeneficiaryNeeds,
    List<string> BeneficiaryRegisteredNeeds,
        decimal TotalSponsorshipReceived,
        decimal TotalSpentFromSponsorship,
        decimal AvailableSponsorshipBalance,
        int RequestedCategoryId,
        string RequestedCategoryName,
        decimal TotalCategoryReceived,
        decimal TotalSpentFromCategory,
        decimal AvailableCategoryBalance
    );

    public record SponsorDisbursementItemDto(
        int Id,
        decimal Amount,
        string Purpose,
        DateTime PaidAt,
        string FundingSource
    );

    public record ChildDisbursementsForSponsorDto(
        decimal TotalFromSponsorship,
        decimal TotalFromCategories,
        decimal GrandTotal,
        List<SponsorDisbursementItemDto> SponsorshipDisbursements,
        List<SponsorDisbursementItemDto> CategoryDisbursements
    );
    public class DisbursementQueryDto
    {
        public DisbursementStatus? Status { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }

    public record PagedResultDto<T>(
        List<T> Items,
        int PageNumber,
        int PageSize,
        int TotalCount,
        int TotalPages,
        bool HasPreviousPage,
        bool HasNextPage
    );



}
