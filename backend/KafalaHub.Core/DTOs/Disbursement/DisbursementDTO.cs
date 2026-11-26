using KafalaHub.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.Core.DTOs.Disbursement
{
    public record BeneficiaryFinancialSummaryDto(
        int BeneficiaryId,
        decimal TotalSponsorshipReceived,      
        decimal TotalSpentFromSponsorship,     
        decimal AvailableSponsorshipBalance,   
        int RequestedCategoryId,
        string RequestedCategoryName,
        decimal TotalCategoryReceived,         
        decimal TotalSpentFromCategory,       
        decimal AvailableCategoryBalance       
    );

    public record ApproveDisbursementDto(
        DisbursementFundingSource FundingSource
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
}
