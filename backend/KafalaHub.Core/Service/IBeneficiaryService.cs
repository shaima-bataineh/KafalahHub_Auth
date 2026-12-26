using KafalaHub.Core.DTOs.Beneficiary;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Service
{
    public interface IBeneficiaryService
    {
        Task<List<BeneficiaryListResponse>> GetAllBeneficiariesAsync(BeneficiaryStatus? status, CancellationToken ct = default);
        Task UpdateBeneficiaryStatusAsync(int id,UpdateBeneficiaryStatusRequest request,CancellationToken ct = default);
        Task<List<BeneficiaryLookupResponse>> GetBeneficiariesForLookupAsync(CancellationToken ct =default);
        Task<CreateBeneficiaryResponse> CreateBeneficiaryAsync(int currentUserId,
            CreateBeneficiaryRequest request,
            FileUploadDto? photo,
            CancellationToken ct = default);// create new deneficiary

        //new 
        Task UpdateBeneficiaryAsync(int id,UpdateBeneficiaryRequest request,FileUploadDto? photo,CancellationToken ct = default);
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
