using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Service.Disbursements
{
    public interface IDisbursementService
    {
        Task<DisbursementResponseDto> RequestDisbursementAsync(CreateDisbursementDto dto, int requestedById, CancellationToken ct = default);
        Task<DisbursementResponseDto> GetByIdAsync(int disbursementId);

        Task<DisbursementResponseDto> ApproveDisbursementAsync(int disbursementId, ApproveDisbursementDto dto, int adminId, CancellationToken ct = default);
        Task<DisbursementResponseDto> RejectDisbursementAsync(int disbursementId, RejectDisbursementDto dto, int adminId, CancellationToken ct = default);
        Task<DisbursementResponseDto> MarkAsPaidAsync(int disbursementId);
        Task<List<DisbursementResponseDto>> GetAllAsync(); Task<BeneficiaryFinancialSummaryDto> GetFinancialSummaryAsync(int beneficiaryId, int needCategoryId);
        Task<ChildDisbursementsForSponsorDto> GetPaidForSponsorAsync(int beneficiaryId, int sponsorId);

        Task<PagedResultDto<DisbursementResponseDto>> GetPagedAsync(
    DisbursementQueryDto query,
    CancellationToken ct = default);
    }
}
