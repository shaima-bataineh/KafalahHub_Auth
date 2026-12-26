using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Repository
{
    public interface IDisbursementRepository
    {
        Task<Disbursement> AddAsync(Disbursement disbursement);
        Task<Disbursement?> GetByIdWithDetailsAsync(int id);
        Task<List<Disbursement>> GetAllWithDetailsAsync();
        Task<BeneficiaryFinancialSummaryDto> GetFinancialSummaryDataAsync(int beneficiaryId, int needCategoryId);
        Task<List<SponsorDisbursementItemDto>> GetPaidByBeneficiaryAsync(int beneficiaryId);
        Task UpdateAsync(Disbursement disbursement);
        Task<(List<Disbursement> Items, int TotalCount)> GetPagedAsync(DisbursementStatus? status, int pageNumber, int pageSize);
        Task<Disbursement?> GetByIdAsync(int id);
        Task DeleteAsync(Disbursement disbursement);

    }
}
