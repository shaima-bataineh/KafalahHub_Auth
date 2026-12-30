using KafalaHub.Core.Entities;

namespace KafalaHub.Core.Repository;

public interface IAuditLogRepository
{
    Task AddAsync(AuditLog log);

    Task<(List<AuditLog> Items, int Total)> SearchAsync(
      int? userId, string? action, DateTime? from, DateTime? toExclusive, int page, int pageSize);
}