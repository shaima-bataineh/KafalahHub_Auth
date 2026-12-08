using KafalaHub.Core.DTOs;
using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Service
{
    public interface IBeneficiaryService
    {
        Task<CreateBeneficiaryResponse> CreateBeneficiaryAsync(int currentUserId,
            CreateBeneficiaryRequest request,
            FileUploadDto? photo,
            CancellationToken ct = default);// create new deneficiary
        Task<CreateBeneficiaryResponse> GetBeneficiaryByIdAsync(int id);
        Task<PagedResultDto<PublicBeneficiaryResponse>> GetWaitingBeneficiariesAsync(
            GetWaitingBeneficiariesRequest request,
            CancellationToken ct = default);

    }
}
