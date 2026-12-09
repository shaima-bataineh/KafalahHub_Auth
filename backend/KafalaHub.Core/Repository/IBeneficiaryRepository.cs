using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Repository
{
    public interface IBeneficiaryRepository
    {
        //Task<List<Beneficiary>> GetAllAsync();
        Task<Beneficiary> AddAsync(Beneficiary beneficiary);
        Task<Beneficiary?> GetByIdAsync(int id);
        Task<(List<Beneficiary> Items, int TotalCount)> GetWaitingBeneficiariesAsync(
            GetWaitingBeneficiariesRequest request,
            CancellationToken ct = default);
    }
}
