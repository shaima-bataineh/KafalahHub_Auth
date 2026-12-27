using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Repository;

public interface ISponsorshipRepository
{
    Task<Beneficiary?> GetBeneficiaryByIdAsync(int beneficiaryId);
    Task<Sponsorship?> GetSponsorshipRequestByIdAsync(int sponsorshipId);
    Task<Sponsorship?> GetByIdAsync(int id);
    Task<bool> IsSponsorOfBeneficiaryAsync(int sponsorId, int beneficiaryId);
    Task<List<Sponsorship>> GetSponsorshipsBySponsorIdAsync(int sponsorId,SponsorshipStatus? status);
    Task<(List<Sponsorship> Items, int TotalCount)> GetAllSponsorshipsAsync(SponsorshipStatus? status, int pageNumber, int pageSize);
    Task<List<Sponsorship>> GetSponsorshipsDueOnAsync(DateTime dueDate);
    Task<List<Sponsorship>> GetOverdueSponsorshipsAsync(DateTime overdueDate);
    Task<List<Sponsorship>> GetSponsorshipRequestsAsync();
    Task<bool> SponsorExistsAsync(int sponsorId);
    Task AddAsync(Sponsorship sponsorship);
    Task<bool> HasActiveSponsorshipAsync(int beneficiaryId);
    Task<List<User>> GetCaseOfficersAsync();
    Task<Sponsorship?> GetPendingRequestAsync(int sponsorId, int beneficiaryId);

    Task<List<Sponsorship>> GetPendingRequestsByBeneficiaryIdAsync(int beneficiaryId,int excludedSponsorshipId);

    Task<Beneficiary?> GetBeneficiaryForUpdateAsync(int beneficiaryId);
    Task SaveChangesAsync();
}