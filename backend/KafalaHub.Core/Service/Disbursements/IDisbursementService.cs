using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Service.Disbursements
{
    public interface IDisbursementService
    {
        Task<DisbursementResponseDto> RequestDisbursementAsync(CreateDisbursementDto dto, int requestedById, CancellationToken ct = default);
        Task<DisbursementResponseDto> GetByIdAsync(int disbursementId);
        Task<List<DisbursementResponseDto>> GetAllAsync();
        Task<PagedResultDto<DisbursementResponseDto>> GetPagedAsync(
    DisbursementQueryDto query,
    CancellationToken ct = default);
    }
}
