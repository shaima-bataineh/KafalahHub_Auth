using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;

namespace KafalaHub.Core.Repository
{
    public interface IDonationRepository
    {
        Task<Donation> AddAsync(Donation donation);
        Task<Donation?> GetByGatewayReferenceAsync(string gatewayReference);
        Task UpdateAsync(Donation donation);
        Task<Sponsorship?> GetSponsorshipByIdAsync(int sponsorshipId);
        Task<bool> NeedCategoryExistsAsync(int needCategoryId);
        Task<List<Donation>> GetExpiredPendingDonationsAsync(DateTime expirationDate);
        Task<(List<Donation> Items, int TotalCount)> GetPagedBySponsorAsync(int sponsorId, DonationStatus? status, int pageNumber, int pageSize);
        Task<(List<Donation> Items, int TotalCount)> GetPagedForStaffAsync(DonationStatus? status, DateTime? fromDateUtc, DateTime? toDateExclusiveUtc, int? needCategoryId, int? sponsorId, int pageNumber, int pageSize);
        Task<(List<Donation> Items, int TotalCount)> GetPagedBySponsorshipAsync(int sponsorshipId, DonationStatus? status, int pageNumber, int pageSize);

        Task<Donation?> GetByIdWithDetailsAsync(int id);
        Task SaveChangesAsync();

    }
}
