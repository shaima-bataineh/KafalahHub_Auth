using KafalaHub.Core.Entities;
using KafalaHub.Core.Enums;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;

namespace KafalaHub.infra.Repository;

public class SponsorshipRepository(AppDbContext context):ISponsorshipRepository
{
    public async Task<Beneficiary?> GetBeneficiaryByIdAsync(int beneficiaryId)
    {
        return await context.Beneficiaries.FirstOrDefaultAsync(b => b.Id == beneficiaryId);
    }
    public async Task<Sponsorship?> GetSponsorshipRequestByIdAsync(int sponsorshipId)
    {
        return await context.Sponsorships.Include(s => s.Beneficiary).Include(s => s.Sponsor).FirstOrDefaultAsync(s => s.Id == sponsorshipId);
    }

    public async Task<Sponsorship?> GetByIdAsync(int id)
    {
        return await context.Sponsorships.FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<bool> IsSponsorOfBeneficiaryAsync(int sponsorId, int beneficiaryId)
    {
        return await context.Sponsorships.AnyAsync(s =>
            s.SponsorId == sponsorId &&
            s.BeneficiaryId == beneficiaryId &&
            (s.Status == SponsorshipStatus.Active || s.Status == SponsorshipStatus.Paused));
    }
    public async Task<List<Sponsorship>> GetSponsorshipsDueOnAsync(DateTime dueDate)
    {
        var jordanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman");

        var localDate = DateTime.SpecifyKind( dueDate.Date,DateTimeKind.Unspecified);

        var startUtc = TimeZoneInfo.ConvertTimeToUtc(localDate,jordanTimeZone);

        var endUtc = TimeZoneInfo.ConvertTimeToUtc(localDate.AddDays(1),jordanTimeZone);

        return await context.Sponsorships.Include(s => s.Sponsor).Where(s =>
                s.Status == SponsorshipStatus.Active && s.NextDueDate.HasValue && s.NextDueDate.Value >= startUtc &&s.NextDueDate.Value < endUtc).ToListAsync();
    }

    public async Task<List<Sponsorship>> GetSponsorshipsBySponsorIdAsync(int sponsorId,SponsorshipStatus? status)
    {
        var query = context.Sponsorships.Include(s => s.Beneficiary).Where(s => s.SponsorId == sponsorId);

        if (status.HasValue)
        {
            query = query.Where(s => s.Status == status.Value);
        }

        return await query.ToListAsync();
    }

    public async Task<(List<Sponsorship> Items, int TotalCount)> GetAllSponsorshipsAsync(
        SponsorshipStatus? status,
        int pageNumber,
        int pageSize)
    {
        var query = context.Sponsorships
            .AsNoTracking()
            .AsQueryable();

        if (status.HasValue)
        {
            query = query.Where(s => s.Status == status.Value);
        }

        var totalCount = await query.CountAsync();

        var items = await query
            .Include(s => s.Beneficiary)
            .Include(s => s.Sponsor)
            .OrderByDescending(s => s.RequestedAt)
            .ThenByDescending(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
    public async Task<List<Sponsorship>> GetOverdueSponsorshipsAsync(DateTime overdueDate)
    {
        var jordanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman");

        var localDate = DateTime.SpecifyKind(overdueDate.Date, DateTimeKind.Unspecified);

        var overdueUtc = TimeZoneInfo.ConvertTimeToUtc(localDate, jordanTimeZone);

        return await context.Sponsorships.Include(s => s.Sponsor).Include(s => s.Beneficiary).ThenInclude(b => b.CreatedBy)
        .Where(s => s.Status == SponsorshipStatus.Active && s.NextDueDate.HasValue && s.NextDueDate.Value < overdueUtc).ToListAsync();
    }
    public async Task<List<Sponsorship>> GetSponsorshipRequestsAsync()
    {
        return await context.Sponsorships.Include(s => s.Beneficiary).Include(s => s.Sponsor).Where(s => s.Status == SponsorshipStatus.Requested) 
            .OrderByDescending(s => s.RequestedAt).ToListAsync();
    }
    public async Task AddAsync(Sponsorship sponsorship)
    {
        await context.Sponsorships.AddAsync(sponsorship);
    }
    public async Task<bool> SponsorExistsAsync(int sponsorId)
    {
        return await context.Users.AnyAsync(u => u.Id == sponsorId);
    }
    public async Task<bool> HasActiveSponsorshipAsync(int beneficiaryId)
    {
        return await context.Sponsorships.AnyAsync(s => s.BeneficiaryId == beneficiaryId && s.Status == SponsorshipStatus.Active);
    }
    public async Task<List<User>> GetCaseOfficersAsync()
    {
        return await context.Users.Include(u => u.Role).Where(u => u.Role.Name == "CaseOfficer" && u.IsActive).ToListAsync();
    }
    public async Task<Sponsorship?> GetPendingRequestAsync(int sponsorId, int beneficiaryId)
    {
        return await context.Sponsorships .FirstOrDefaultAsync(s => s.SponsorId == sponsorId && s.BeneficiaryId == beneficiaryId && s.Status == SponsorshipStatus.Requested);
    }

    public async Task<List<Sponsorship>> GetPendingRequestsByBeneficiaryIdAsync(int beneficiaryId,int excludedSponsorshipId)
    {
        return await context.Sponsorships.Include(s => s.Sponsor).Where(s =>s.BeneficiaryId == beneficiaryId && s.Id != excludedSponsorshipId &&s.Status == SponsorshipStatus.Requested).ToListAsync();
    }
    public async Task<Beneficiary?> GetBeneficiaryForUpdateAsync(int beneficiaryId)
    {
        return await context.Beneficiaries.FromSqlInterpolated($"SELECT * FROM \"Beneficiaries\" WHERE \"Id\" = {beneficiaryId} FOR UPDATE").AsTracking().SingleOrDefaultAsync();ٍٍ
    }
    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}