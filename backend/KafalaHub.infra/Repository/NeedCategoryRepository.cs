using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;

namespace KafalaHub.infra.Repository
{
    public class NeedCategoryRepository(AppDbContext db) : INeedCategoryRepository //Primary Constructor
    {

        public async Task<List<NeedCategory>> GetAllAsync()
        {
            return await db.NeedCategories.ToListAsync();
        }
        public async Task<NeedCategory?> GetByIdAsync(int id)
        {
            return await db.NeedCategories.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await db.NeedCategories.AnyAsync(c => c.Id == id);
        }
        // Retrieves the selected need categories when creating a beneficiary.
        public async Task<List<NeedCategory>> GetByIdsAsync(List<int> ids)
        {
            return await db.NeedCategories.Where(c => ids.Contains(c.Id)).ToListAsync();
        }
        public async Task<NeedCategory> CreateAsync(NeedCategory category)
        {
            db.NeedCategories.Add(category);
            await db.SaveChangesAsync();

            return category;
        }
        public async Task UpdateAsync(NeedCategory category)
        {
            db.NeedCategories.Update(category);
            await db.SaveChangesAsync();
        }

        public async Task<NeedCategory?> DeleteAsync(int id)
        {
            var category = await db.NeedCategories.FindAsync(id);
            if (category == null)
            {
                return null;
            }

            db.NeedCategories.Remove(category);
            await db.SaveChangesAsync();

            return category;
        }

        // check if one record at least connect with status
        public async Task<bool> IsUsedAsync(int id)
        {
            return await db.BeneficiaryNeeds.AnyAsync(bn => bn.NeedCategoryId == id) || await db.Donations
                .AnyAsync(d => d.NeedCategoryId == id) || await db.Disbursements.AnyAsync(d => d.NeedCategoryId == id);


        }

     
    }
}


