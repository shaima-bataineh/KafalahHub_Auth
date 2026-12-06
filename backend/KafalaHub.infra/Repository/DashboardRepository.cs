using KafalaHub.Core.Enums;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
namespace KafalaHub.infra.Repository
{
    public class DashboardRepository(AppDbContext db) : IDashboardRepository
    {
        public Task<int> CountActiveSponsorshipsAsync() =>
        db.Sponsorships.CountAsync(s => s.Status == SponsorshipStatus.Active);

        public Task<int> CountWaitingBeneficiariesAsync() =>
            db.Beneficiaries.CountAsync(b => b.Status == BeneficiaryStatus.Waiting);

        public Task<decimal> SumPaidAsync(DateTime fromUtc, DateTime toUtc) =>
            db.Donations.Where(d => d.Status == DonationStatus.Paid && d.PaidAt >= fromUtc && d.PaidAt < toUtc).SumAsync(d => d.Amount);

        public Task<int> CountActiveOrPausedSponsorshipsAsync() =>
            db.Sponsorships.CountAsync(s => s.Status == SponsorshipStatus.Active || s.Status == SponsorshipStatus.Paused);

        public Task<int> CountActiveOrPausedSponsorshipsPaidAsync(DateTime fromUtc, DateTime toUtc) =>
            db.Donations
                .Where(d => d.Status == DonationStatus.Paid
                         && d.SponsorshipId != null
                         && d.PaidAt >= fromUtc && d.PaidAt < toUtc
                         && (d.Sponsorship!.Status == SponsorshipStatus.Active
                             || d.Sponsorship.Status == SponsorshipStatus.Paused))
                .Select(d => d.SponsorshipId)
                .Distinct()
                .CountAsync();

        public Task<decimal> SumPaidBySponsorAsync(int sponsorId) =>
            db.Donations.Where(d => d.SponsorId == sponsorId && d.Status == DonationStatus.Paid).SumAsync(d => d.Amount);

        public Task<int> CountActiveSponsorshipsBySponsorAsync(int sponsorId) =>
            db.Sponsorships.CountAsync(s =>
                s.SponsorId == sponsorId && s.Status == SponsorshipStatus.Active);

        public Task<int> CountPaidBySponsorAsync(int sponsorId, DateTime fromUtc, DateTime toUtc) =>
            db.Donations.CountAsync(d =>
                d.SponsorId == sponsorId && d.Status == DonationStatus.Paid
                && d.PaidAt >= fromUtc && d.PaidAt < toUtc);
    }
}
