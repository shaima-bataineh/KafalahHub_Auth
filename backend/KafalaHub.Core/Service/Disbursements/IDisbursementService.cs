using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Service.Disbursements
{
    public interface IDisbursementService
    {
        Task<DisbursementResponseDto> RequestDisbursementAsync(CreateDisbursementDto dto, int requestedById);
        Task<DisbursementResponseDto> GetByIdAsync(int disbursementId);

        Task<DisbursementResponseDto> ApproveDisbursementAsync(int disbursementId, ApproveDisbursementDto dto, int adminId);
        Task<DisbursementResponseDto> RejectDisbursementAsync(int disbursementId, RejectDisbursementDto dto, int adminId);
        Task<DisbursementResponseDto> MarkAsPaidAsync(int disbursementId);
        Task<List<DisbursementResponseDto>> GetAllAsync(); Task<BeneficiaryFinancialSummaryDto> GetFinancialSummaryAsync(int beneficiaryId, int needCategoryId);
        Task<ChildDisbursementsForSponsorDto> GetPaidForSponsorAsync(int beneficiaryId, int sponsorId);

        Task<PagedResultDto<DisbursementResponseDto>> GetPagedAsync(DisbursementQueryDto query);
        Task<DisbursementResponseDto> UpdateDisbursementAsync(int disbursementId, UpdateDisbursementDto dto);
        Task DeleteDisbursementAsync(int disbursementId);
    }
}
