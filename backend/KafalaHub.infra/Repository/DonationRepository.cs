using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;

namespace KafalaHub.infra.Repository
{
    public class DonationRepository(AppDbContext db) : IDonationRepository
    {
        public async Task<Donation> AddAsync(Donation donation)
        {
            db.Donations.Add(donation);
            await db.SaveChangesAsync();
            return donation;



        }

        public async Task<Donation?> GetByGatewayReferenceAsync(string orderId)
        {
            return await db.Donations
                    .Include(d => d.Sponsorship)
                    .Include(d => d.NeedCategory)
                    .FirstOrDefaultAsync(d => d.GatewayReference == orderId);
        }

        public async Task<Sponsorship?> GetSponsorshipByIdAsync(int sponsorshipId)
        {
            return await db.Sponsorships
         .FirstOrDefaultAsync(s => s.Id == sponsorshipId);
        }

        public async Task<bool> NeedCategoryExistsAsync(int needCategoryId)
        {
            return await db.NeedCategories
                    .AnyAsync(c => c.Id == needCategoryId);
        }

        public async Task UpdateAsync(Donation donation)
        {
            db.Donations.Update(donation);
            await db.SaveChangesAsync();
        }
    }
}
