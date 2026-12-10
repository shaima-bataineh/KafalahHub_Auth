using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Repository
{
    public interface IBeneficiaryRepository
    {
        //Task<List<Beneficiary>> GetAllAsync();
        Task<Beneficiary> AddAsync(Beneficiary beneficiary);
        Task<Beneficiary?> GetByIdAsync(int id);
        Task<Beneficiary?> GetDetailsByIdAsync(int id);
        Task<Beneficiary?> GetHistoryByIdAsync(int id);
    }
}
