using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;

namespace KafalaHub.infra.Repository
{
    public class BeneficiaryRepository(AppDbContext db) : IBeneficiaryRepository //Primary Constructor 
    {
        //public async Task<List<Beneficiary>> GetAllAsync()
        //{
        //    return await db.Beneficiaries.ToListAsync();
        //}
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



    }
}
