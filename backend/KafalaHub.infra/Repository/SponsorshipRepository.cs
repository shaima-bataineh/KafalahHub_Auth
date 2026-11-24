using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace KafalaHub.infra.Repository
{
    public class SponsorshipRepository : ISponsorshipRepository
    {
        private readonly AppDbContext _context;

        public SponsorshipRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Beneficiary?> GetBeneficiaryByIdAsync(int beneficiaryId)
        {
            return await _context.Beneficiaries.FirstOrDefaultAsync(b => b.Id == beneficiaryId);
        }

        public async Task AddAsync(Sponsorship sponsorship)
        {
            await _context.Sponsorships.AddAsync(sponsorship);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
