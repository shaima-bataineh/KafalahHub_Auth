using KafalaHub.Core.DTOs.Beneficiary;
using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Service
{
    public interface IBeneficiaryService
    {
        Task<List<BeneficiaryListResponse>> GetAllBeneficiariesAsync(CancellationToken ct = default);

        Task<CreateBeneficiaryResponse> CreateBeneficiaryAsync(int currentUserId,
            CreateBeneficiaryRequest request,
            FileUploadDto? photo,
            CancellationToken ct = default);// create new deneficiary
        Task<CreateBeneficiaryResponse> GetBeneficiaryByIdAsync(int id);

        // Public details for Visitors and Sponsors
        Task<PublicBeneficiaryDetailsResponse> GetPublicDetailsByIdAsync(int id);

        // Full details for Admin and CaseOfficer
        Task<BeneficiaryStaffDetailsResponse> GetStaffDetailsByIdAsync(int id);
        Task<BeneficiaryHistoryResponse> GetHistoryByIdAsync(int id);
        Task<PagedResultDto<PublicBeneficiaryResponse>> GetWaitingBeneficiariesAsync(
            GetWaitingBeneficiariesRequest request,
            CancellationToken ct = default);

    }
}
