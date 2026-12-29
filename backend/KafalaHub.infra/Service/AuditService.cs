using KafalaHub.Core.DTOs.AuditLogs;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Entities;
using KafalaHub.Core.Repository;
using KafalaHub.Core.Security;
using KafalaHub.Core.Service;
using Microsoft.Extensions.Logging;

namespace KafalaHub.infra.Service;

public class AuditService(
  IAuditLogRepository auditLogs,
  ICurrentUserService currentUser,
  ILogger<AuditService> logger) : IAuditService
{
    private const int MaxPageSize = 50;
    private const int MaxDetailsLength = 1000;

    public async Task LogAsync(string action, string entityName, int entityId, string? details = null)
    {
        // background jobs have no signed-in user, so there is nothing to record
        if (currentUser.UserId is not int userId)
            return;

        try
        {
            await auditLogs.AddAsync(new AuditLog
            {
                UserId = userId,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Details = details?.Length > MaxDetailsLength ? details[..MaxDetailsLength] : details,
                Timestamp = DateTime.UtcNow
            });
        }
        catch (Exception ex)
        {
            // the log must never break the action that was already done
            logger.LogError(ex, "Could not write audit log entry {Action} for {Entity} {EntityId}.",
              action, entityName, entityId);
        }
    }

    public async Task<PagedResultDto<AuditLogDto>> GetLogsAsync(AuditLogQueryDto query)
    {
        var page = Math.Max(query.PageNumber, 1);
        var pageSize = Math.Clamp(query.PageSize, 1, MaxPageSize);

        var from = query.From?.ToDateTime(TimeOnly.MinValue);
        // the end date is inclusive, so search up to the start of the next day
        var toExclusive = query.To?.AddDays(1).ToDateTime(TimeOnly.MinValue);

        var (items, total) = await auditLogs.SearchAsync(
          query.UserId, query.Action?.Trim(), from, toExclusive, page, pageSize);

        var totalPages = (int)Math.Ceiling(total / (double)pageSize);

        return new PagedResultDto<AuditLogDto>(
          items.Select(a => new AuditLogDto(
            a.Id, a.UserId, a.User.FullName, a.Action, a.EntityName, a.EntityId, a.Details, a.Timestamp)).ToList(),
          page,
          pageSize,
          total,
          totalPages,
          HasPreviousPage: page > 1,
          HasNextPage: page < totalPages);
    }
}