using KafalaHub.Core.DTOs.Beneficiary;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;

namespace KafalaHub.infra.Repository
{
    public class BeneficiaryRepository(AppDbContext db) : IBeneficiaryRepository //Primary Constructor 
    {
        public async Task<List<Beneficiary>> GetAllAsync(BeneficiaryStatus? status,CancellationToken ct
            =default)
        {
             return await db.Beneficiaries
                .AsNoTracking()
                .Include(b => b.BeneficiaryNeeds)
                 .ThenInclude(bn => bn.NeedCategory)

                 .Where(b => status == null || b.Status == status)
                 .OrderByDescending(b => b.CreatedAt)
                .ToListAsync(ct);
        }

        public async Task<List<Beneficiary>> GetBeneficiariesForLookupAsync(CancellationToken ct = default)
        {
            return await db.Beneficiaries
                .AsNoTracking()
                .Where(b => b.Status == BeneficiaryStatus.Waiting ||
                b.Status == BeneficiaryStatus.Sponsored)
                .ToListAsync(ct);
        }

        public async Task SaveChangesAsync(CancellationToken ct = default)
        {
            await db.SaveChangesAsync(ct);
        }
        public async Task<Beneficiary> AddAsync(Beneficiary beneficiary)
        {
            db.Beneficiaries.Add(beneficiary);
            await db.SaveChangesAsync();
            return beneficiary;
        }
        public async Task<Beneficiary?> GetByIdAsync(int id)
        {
            return await db.Beneficiaries
                .Include(b => b.BeneficiaryNeeds) // Include beneficiary needs to load related need category IDs for the response mapping.
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await db.Beneficiaries.AnyAsync(b => b.Id == id);
        }
        public async Task<Beneficiary?> GetDetailsByIdAsync(int id)
        {
            // Beneficiary → BeneficiaryNeeds → NeedCategory

            return await db.Beneficiaries
                .AsNoTracking() // read data not modify
                .Include(b => b.BeneficiaryNeeds)
                .ThenInclude(bn => bn.NeedCategory) // return category link within record
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        // Get beneficiary with its sponsorship and payment history
        // Beneficiary → Sponsorships → Donations
        public async Task<Beneficiary?> GetHistoryByIdAsync(int id)
        {
            return await db.Beneficiaries
                .AsNoTracking()
                .Include(b => b.Sponsorships) // return beneficiary with all recordsponorship related
                .ThenInclude(s => s.Donations)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<(List<Beneficiary> Items, int TotalCount)> GetWaitingBeneficiariesAsync(
            GetWaitingBeneficiariesRequest request,
            CancellationToken ct = default)
        {
            var query = db.Beneficiaries
                .AsNoTracking()
                .Where(b => b.Status == BeneficiaryStatus.Waiting);
            // city filter
            if (!string.IsNullOrWhiteSpace(request.City))
            {
                var city = request.City.Trim().ToLower();
                query = query.Where(b => b.City.ToLower().Contains(city));

            }
            var today = DateOnly.FromDateTime(DateTime.UtcNow);

            if (request.MinAge.HasValue)
            {
                var minDateOfBirth = today.AddYears(-request.MinAge.Value);

                query = query.Where(b =>
                    b.DateOfBirth <= minDateOfBirth);
            }

            if (request.MaxAge.HasValue)
            {
                var maxDateOfBirth =
                    today.AddYears(-(request.MaxAge.Value + 1));

                query = query.Where(b =>
                    b.DateOfBirth > maxDateOfBirth);
            }

            //gender filter
            if (request.Gender.HasValue)
            {
                query = query.Where(b => b.Gender == request.Gender.Value);
            }

            //need category filter
            if (request.NeedCategoryId.HasValue)
            {
                query = query.Where(b => b.BeneficiaryNeeds.Any(bn => bn.NeedCategoryId == request.NeedCategoryId.Value));
            }
            // Get total count before pagination
            var totalCount = await query.CountAsync(ct);

            // Sorting
            query = request.SortBy switch
            {
                BeneficiarySortBy.AgeAsc => query
                    .OrderByDescending(b => b.DateOfBirth)
                    .ThenByDescending(b => b.Id),

                BeneficiarySortBy.AgeDesc => query
                    .OrderBy(b => b.DateOfBirth)
                    .ThenByDescending(b => b.Id),

                _ => query
                    .OrderByDescending(b => b.CreatedAt)
                    .ThenByDescending(b => b.Id)
            };
            // Pagination

            var pageNumber = Math.Max(request.PageNumber, 1);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return (items, totalCount);

        }



    }
}
