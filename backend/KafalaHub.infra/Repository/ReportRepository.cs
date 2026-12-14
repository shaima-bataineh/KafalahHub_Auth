using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace KafalaHub.infra.Repository
{
    public class ReportRepository(AppDbContext db) : IReportRepository
    {
        public async Task<List<Donation>> GetPaidDonationsAsync(DateTime fromUtc, DateTime toExclusiveUtc) =>
            await db.Donations
                .AsNoTracking()
                .Include(d => d.Sponsor)
                .Include(d => d.NeedCategory)
                .Include(d => d.Sponsorship)
                    .ThenInclude(s => s!.Beneficiary)
                .Where(d => d.Status == DonationStatus.Paid
                         && d.PaidAt >= fromUtc && d.PaidAt < toExclusiveUtc)
                .OrderBy(d => d.PaidAt).ThenBy(d => d.Id)
                .ToListAsync();
    }
}
