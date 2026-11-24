using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Repository;

public interface ISponsorshipRepository
{
    Task<Beneficiary?> GetBeneficiaryByIdAsync(int beneficiaryId);

    Task AddAsync(Sponsorship sponsorship);

    Task SaveChangesAsync();
}