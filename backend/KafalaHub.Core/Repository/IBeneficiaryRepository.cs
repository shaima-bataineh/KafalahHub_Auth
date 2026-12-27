using KafalaHub.Core.DTOs.Beneficiary;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Repository
{
    public interface IBeneficiaryRepository
    {
        //all status of beneficiary 10
        Task<List<Beneficiary>> GetAllAsync(BeneficiaryStatus? status,CancellationToken ct =default);
        //
        Task<List<Beneficiary>> GetBeneficiariesForLookupAsync(CancellationToken ct = default);

        Task SaveChangesAsync(CancellationToken ct = default);
        Task<Beneficiary> AddAsync(Beneficiary beneficiary);
        Task<Beneficiary?> GetByIdAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<Beneficiary?> GetDetailsByIdAsync(int id);
        Task<Beneficiary?> GetHistoryByIdAsync(int id);
        Task<(List<Beneficiary> Items, int TotalCount)> GetWaitingBeneficiariesAsync(
            GetWaitingBeneficiariesRequest request,
            CancellationToken ct = default);
    }
}
