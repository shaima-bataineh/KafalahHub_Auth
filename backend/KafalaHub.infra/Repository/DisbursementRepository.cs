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




        public async Task<(List<Disbursement> Items, int TotalCount)> GetPagedAsync(
        DisbursementStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken ct = default)
        {
            var query = db.Disbursements
                .AsNoTracking()
                .AsQueryable();

            if (status.HasValue)
                query = query.Where(d => d.Status == status.Value);

            var totalCount = await query.CountAsync(ct);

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
                .ToListAsync(ct);

            return (items, totalCount);
        }


    }
}

