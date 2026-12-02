using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;

namespace KafalaHub.infra.Repository
{
    public class DisbursementRepository(AppDbContext db) : IDisbursementRepository
    {
        public async Task<Disbursement> AddAsync(Disbursement disbursement)
        {
            db.Disbursements.Add(disbursement);
            await db.SaveChangesAsync();
            return disbursement;
        }

        public async Task<Disbursement?> GetByIdWithDetailsAsync(int id)
        {
            return await db.Disbursements
.AsSplitQuery()
    .Include(d => d.Beneficiary)
        .ThenInclude(b => b.BeneficiaryNeeds)
            .ThenInclude(bn => bn.NeedCategory)
                .Include(d => d.NeedCategory)
                .Include(d => d.RequestedBy)
                .Include(d => d.DecidedBy)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task<List<Disbursement>> GetAllWithDetailsAsync()
        {
            return await db.Disbursements.AsNoTracking()
            .AsSplitQuery()
            .Include(d => d.Beneficiary)
                .ThenInclude(b => b.BeneficiaryNeeds)
                    .ThenInclude(bn => bn.NeedCategory)
                .Include(d => d.NeedCategory)
                .Include(d => d.RequestedBy)
                .Include(d => d.DecidedBy)
                .OrderByDescending(d => d.CreatedAt)
                .ToListAsync();
        }

        public async Task<bool> UserExistsAsync(int userId)
        {
            return await db.Users.AnyAsync(u => u.Id == userId);
        }
        public async Task<bool> BeneficiaryExistsAsync(int beneficiaryId)
        {
            return await db.Beneficiaries.AnyAsync(b => b.Id == beneficiaryId);
        }

        public async Task<bool> NeedCategoryExistsAsync(int needCategoryId)
        {
            return await db.NeedCategories.AnyAsync(c => c.Id == needCategoryId);
        }


        public async Task UpdateAsync(Disbursement disbursement)
        {
            if (db.Entry(disbursement).State == EntityState.Detached)
                db.Disbursements.Update(disbursement);

            await db.SaveChangesAsync();
        }
        public async Task<bool> IsSponsorOfBeneficiaryAsync(int sponsorId, int beneficiaryId)
        {
            return await db.Sponsorships.AnyAsync(s =>
                s.SponsorId == sponsorId &&
                s.BeneficiaryId == beneficiaryId &&
                (s.Status == SponsorshipStatus.Active || s.Status == SponsorshipStatus.Paused));
        }

        public async Task<BeneficiaryFinancialSummaryDto> GetFinancialSummaryDataAsync(int beneficiaryId, int needCategoryId)
        {
            var beneficiaryName = await db.Beneficiaries
                .Where(b => b.Id == beneficiaryId)
                .Select(b => b.FullName)
                .FirstOrDefaultAsync() ?? string.Empty;

            var categoryName = await db.NeedCategories
                .Where(c => c.Id == needCategoryId)
                .Select(c => c.Name)
                .FirstOrDefaultAsync() ?? string.Empty;

            var beneficiaryNeeds = await db.BeneficiaryNeeds
                .Where(bn => bn.BeneficiaryId == beneficiaryId)
                .Select(bn => new { bn.NeedCategoryId, CategoryName = bn.NeedCategory.Name })
                .ToListAsync();

            var registeredNeeds = beneficiaryNeeds
                .Select(x => x.CategoryName)
                .ToList();

            var isWithinNeeds = beneficiaryNeeds
                .Any(x => x.NeedCategoryId == needCategoryId);

            var totalSponsorshipReceived = await db.Donations
                .Where(d => d.Status == DonationStatus.Paid
                         && d.Sponsorship != null
                         && d.Sponsorship.BeneficiaryId == beneficiaryId)
                .SumAsync(d => (decimal?)d.Amount) ?? 0m;

            var totalSpentFromSponsorship = await db.Disbursements
                .Where(d => d.BeneficiaryId == beneficiaryId
                         && (d.Status == DisbursementStatus.Paid || d.Status == DisbursementStatus.Approved)
                         && d.FundingSource == DisbursementFundingSource.Sponsorship)
                .SumAsync(d => (decimal?)d.Amount) ?? 0m;

            var totalCategoryReceived = await db.Donations
                .Where(d => d.Status == DonationStatus.Paid
                         && d.NeedCategoryId == needCategoryId)
                .SumAsync(d => (decimal?)d.Amount) ?? 0m;

            var totalSpentFromCategory = await db.Disbursements
                .Where(d => d.NeedCategoryId == needCategoryId
                         && (d.Status == DisbursementStatus.Paid || d.Status == DisbursementStatus.Approved)
                         && d.FundingSource == DisbursementFundingSource.NeedCategory)
                .SumAsync(d => (decimal?)d.Amount) ?? 0m;

            return new BeneficiaryFinancialSummaryDto(
                BeneficiaryId: beneficiaryId,
                BeneficiaryName: beneficiaryName,
                IsWithinBeneficiaryNeeds: isWithinNeeds,
                BeneficiaryRegisteredNeeds: registeredNeeds,
                TotalSponsorshipReceived: totalSponsorshipReceived,
                TotalSpentFromSponsorship: totalSpentFromSponsorship,
                AvailableSponsorshipBalance: totalSponsorshipReceived - totalSpentFromSponsorship,
                RequestedCategoryId: needCategoryId,
                RequestedCategoryName: categoryName,
                TotalCategoryReceived: totalCategoryReceived,
                TotalSpentFromCategory: totalSpentFromCategory,
                AvailableCategoryBalance: totalCategoryReceived - totalSpentFromCategory
            );
        }
        public async Task<(List<Disbursement> Items, int TotalCount)> GetPagedAsync( DisbursementStatus? status,int pageNumber, int pageSize)
        {
            var query = db.Disbursements
                .AsNoTracking()
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);

            var totalCount = await query.CountAsync();

            var items = await query
             .AsSplitQuery()
    .Include(d => d.Beneficiary)
        .ThenInclude(b => b.BeneficiaryNeeds)
            .ThenInclude(bn => bn.NeedCategory)
                .Include(d => d.NeedCategory)
                .Include(d => d.RequestedBy)
                .Include(d => d.DecidedBy)
                .OrderByDescending(d => d.CreatedAt)
                .ThenByDescending(d => d.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }


        //public Task<List<SponsorDisbursementItemDto>> GetPaidByBeneficiaryAsync(int beneficiaryId)
        //{
        //    throw new NotImplementedException();
        //}


        public async Task<List<SponsorDisbursementItemDto>> GetPaidByBeneficiaryAsync(int beneficiaryId)
        {
            return await db.Disbursements
                .Where(d => d.BeneficiaryId == beneficiaryId && d.Status == DisbursementStatus.Paid)
                .OrderByDescending(d => d.PaidAt)
                .Select(d => new SponsorDisbursementItemDto(
                    d.Id,
                    d.Amount,
                    d.NeedCategory.Name,
                    d.PaidAt!.Value,
                    d.FundingSource != null ? d.FundingSource.ToString()! : nameof(DisbursementFundingSource.Sponsorship)
                ))
                .ToListAsync();
        }
        public async Task<Disbursement?> GetByIdAsync(int id)
        {
            return await db.Disbursements.FirstOrDefaultAsync(d => d.Id == id);
        }

        public async Task DeleteAsync(Disbursement disbursement)
        {
            db.Disbursements.Remove(disbursement);
            await db.SaveChangesAsync();
        }
    }
}

