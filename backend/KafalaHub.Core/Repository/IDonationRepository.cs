using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Repository
{
    public interface IDonationRepository
    {
        Task<Donation> AddAsync(Donation donation);
        Task<Donation?> GetByGatewayReferenceAsync(string gatewayReference);
        Task UpdateAsync(Donation donation);
        Task<Sponsorship?> GetSponsorshipByIdAsync(int sponsorshipId);
        Task<bool> NeedCategoryExistsAsync(int needCategoryId);
    }
}
