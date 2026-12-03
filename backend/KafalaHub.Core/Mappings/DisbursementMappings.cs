using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Mappings
{
    public static class DisbursementMappings
    {
        public static ChildDisbursementsForSponsorDto ToSponsorDisbursementsDto(
this List<SponsorDisbursementItemDto> allPaid)
        {
            var sponsorshipList = allPaid
                .Where(d => d.FundingSource == nameof(DisbursementFundingSource.Sponsorship))
                .ToList();

            var categoryList = allPaid
                .Where(d => d.FundingSource == nameof(DisbursementFundingSource.NeedCategory))
                .ToList();

            var totalFromSponsorship = sponsorshipList.Sum(x => x.Amount);
            var totalFromCategories = categoryList.Sum(x => x.Amount);

            return new ChildDisbursementsForSponsorDto(
                TotalFromSponsorship: totalFromSponsorship,
                TotalFromCategories: totalFromCategories,
                GrandTotal: totalFromSponsorship + totalFromCategories,
                SponsorshipDisbursements: sponsorshipList,
                CategoryDisbursements: categoryList
            );
        }
        public static Disbursement ToEntity(this CreateDisbursementDto dto, int requestedById, string invoiceUrl)
        {
            return new Disbursement
            {
                BeneficiaryId = dto.BeneficiaryId,
                NeedCategoryId = dto.NeedCategoryId,
                Amount = dto.Amount,
                Description = dto.Description.Trim(),
                InvoiceUrl = invoiceUrl,
                Status = DisbursementStatus.Requested,
                FundingSource = null,
                RequestedById = requestedById,
                CreatedAt = DateTime.UtcNow
            };
        }

        public static DisbursementResponseDto ToDto(this Disbursement disbursement)

        {
            var beneficiaryNeeds = disbursement.Beneficiary?.BeneficiaryNeeds
        .Where(bn => bn.NeedCategory is not null)
        .Select(bn => bn.NeedCategory.Name)
        .ToList() ?? [];

            var isWithinNeeds = disbursement.Beneficiary?.BeneficiaryNeeds
                .Any(bn => bn.NeedCategoryId == disbursement.NeedCategoryId) ?? false;
            return new DisbursementResponseDto(
                disbursement.Id,
                disbursement.BeneficiaryId,
                disbursement.Beneficiary?.FullName ?? string.Empty,
                disbursement.NeedCategoryId,
                disbursement.NeedCategory?.Name ?? string.Empty, beneficiaryNeeds,
        isWithinNeeds,
                disbursement.Amount,
                disbursement.Description,
                disbursement.InvoiceUrl,
                disbursement.Status.ToString(),
                disbursement.FundingSource?.ToString(),
                disbursement.RequestedById,
                disbursement.RequestedBy?.FullName ?? string.Empty,
                disbursement.DecidedById,
                disbursement.DecidedBy?.FullName,
                disbursement.DecisionReason,
                disbursement.CreatedAt,
                disbursement.DecisionAt,
                disbursement.PaidAt
            );
        }


        public static BeneficiaryFinancialSummaryDto ToFinancialSummaryDto(
            this Beneficiary beneficiary,
            NeedCategory needCategory,
            decimal totalSponsorshipReceived,
            decimal totalSpentFromSponsorship,
            decimal totalCategoryReceived,
            decimal totalSpentFromCategory)
        {
            var registeredNeeds = beneficiary.BeneficiaryNeeds?
                .Where(bn => bn.NeedCategory is not null)
                .Select(bn => bn.NeedCategory.Name)
                .ToList() ?? [];

            var isWithinNeeds = beneficiary.BeneficiaryNeeds?
                .Any(bn => bn.NeedCategoryId == needCategory.Id) ?? false;

            return new BeneficiaryFinancialSummaryDto(
                BeneficiaryId: beneficiary.Id,
                BeneficiaryName: beneficiary.FullName,
                IsWithinBeneficiaryNeeds: isWithinNeeds,
                BeneficiaryRegisteredNeeds: registeredNeeds,
                TotalSponsorshipReceived: totalSponsorshipReceived,
                TotalSpentFromSponsorship: totalSpentFromSponsorship,
                AvailableSponsorshipBalance: totalSponsorshipReceived - totalSpentFromSponsorship,
                RequestedCategoryId: needCategory.Id,
                RequestedCategoryName: needCategory.Name,
                TotalCategoryReceived: totalCategoryReceived,
                TotalSpentFromCategory: totalSpentFromCategory,
                AvailableCategoryBalance: totalCategoryReceived - totalSpentFromCategory
            );
        }
    }
}
