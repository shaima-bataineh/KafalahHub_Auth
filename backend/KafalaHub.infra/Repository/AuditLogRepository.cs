using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.infra.Data;
using Microsoft.EntityFrameworkCore;

namespace KafalaHub.infra.Repository;

public class AuditLogRepository(AppDbContext context) : IAuditLogRepository
{
    public async Task AddAsync(AuditLog log)
    {
        context.AuditLogs.Add(log);
        await context.SaveChangesAsync();
    }

    public async Task<(List<AuditLog> Items, int Total)> SearchAsync(
      int? userId, string? action, DateTime? from, DateTime? toExclusive, int page, int pageSize)
    {
        var query = context.AuditLogs.AsNoTracking().Include(a => a.User).AsQueryable();

        if (userId.HasValue)
            query = query.Where(a => a.UserId == userId.Value);

        if (!string.IsNullOrWhiteSpace(action))
            query = query.Where(a => a.Action == action);

        if (from.HasValue)
            query = query.Where(a => a.Timestamp >= from.Value);

        if (toExclusive.HasValue)
            query = query.Where(a => a.Timestamp < toExclusive.Value);

        var total = await query.CountAsync();

        var items = await query
          .OrderByDescending(a => a.Timestamp)
          .ThenByDescending(a => a.Id)
          .Skip((page - 1) * pageSize)
          .Take(pageSize)
          .ToListAsync();

        return (items, total);
    }
}