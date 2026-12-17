using KafalaHub.Core.DTOs;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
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
                    .Include(d => d.Sponsor)
                    .Include(d => d.Sponsorship)
                    .Include(d => d.NeedCategory)
                    .FirstOrDefaultAsync(d => d.GatewayReference == orderId);
        }

        public async Task<(List<Donation> Items, int TotalCount)> GetPagedBySponsorAsync(int sponsorId, DonationStatus? status, int pageNumber, int pageSize)
        {
            var query = db.Donations
                    .AsNoTracking()
                    .Where(d => d.SponsorId == sponsorId);

            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .Include(d => d.NeedCategory)
                .Include(d => d.Sponsorship)
                    .ThenInclude(s => s!.Beneficiary)
                .OrderByDescending(d => d.PaidAt ?? d.CreatedAt)
                .ThenByDescending(d => d.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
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
        public async Task<List<Donation>> GetExpiredPendingDonationsAsync(DateTime expirationDate)
        {
            return await db.Donations  .Include(d => d.Sponsor).Where(d =>d.Status == DonationStatus.Pending && d.CreatedAt < expirationDate).ToListAsync();
        }
        public async Task<(List<Donation> Items, int TotalCount)> GetPagedForStaffAsync(DonationStatus? status, DateTime? fromDateUtc, DateTime? toDateExclusiveUtc, int? needCategoryId, int? sponsorId, int pageNumber, int pageSize)
        {
            var query = db.Donations
                 .AsNoTracking()
                 .AsQueryable();

            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);

            if (sponsorId.HasValue)
                query = query.Where(d => d.SponsorId == sponsorId.Value);

            if (needCategoryId.HasValue)
                query = query.Where(d => d.NeedCategoryId == needCategoryId.Value);

            if (fromDateUtc.HasValue)
                query = query.Where(d => (d.PaidAt ?? d.CreatedAt) >= fromDateUtc.Value);

            if (toDateExclusiveUtc.HasValue)
                query = query.Where(d => (d.PaidAt ?? d.CreatedAt) < toDateExclusiveUtc.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .Include(d => d.Sponsor)
                .Include(d => d.NeedCategory)
                .Include(d => d.Sponsorship)
                    .ThenInclude(s => s!.Beneficiary)
                .OrderByDescending(d => d.PaidAt ?? d.CreatedAt)
                .ThenByDescending(d => d.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<(List<Donation> Items, int TotalCount)> GetPagedBySponsorshipAsync(int sponsorshipId, DonationStatus? status, int pageNumber, int pageSize)
        {
            var query = db.Donations
                    .AsNoTracking()
                    .Where(d => d.SponsorshipId == sponsorshipId);

            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(d => d.PaidAt ?? d.CreatedAt)
                .ThenByDescending(d => d.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Donation?> GetByIdWithDetailsAsync(int id)
        {
            return await db.Donations
                .AsNoTracking()
                .Include(d => d.Sponsor)
                .Include(d => d.NeedCategory)
                .Include(d => d.Sponsorship)
                    .ThenInclude(s => s!.Beneficiary)
                .FirstOrDefaultAsync(d => d.Id == id);
        }
        public async Task SaveChangesAsync()
        {
            await db.SaveChangesAsync();
        }

    }
}
