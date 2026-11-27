using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Repository;

public interface ISponsorshipRepository
{
    Task<Beneficiary?> GetBeneficiaryByIdAsync(int beneficiaryId);
    Task<Sponsorship?> GetSponsorshipRequestByIdAsync(int sponsorshipId);
    Task<bool> SponsorExistsAsync(int sponsorId);
    Task AddAsync(Sponsorship sponsorship);
    Task<bool> HasActiveSponsorshipAsync(int beneficiaryId);
    Task SaveChangesAsync();
}