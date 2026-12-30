using KafalaHub.Core.DTOs.AuditLogs;
using KafalaHub.Core.DTOs.Disbursement;

namespace KafalaHub.Core.Service;

public interface IAuditService
{
    // records an action done by the signed-in user; never throws
    Task LogAsync(string action, string entityName, int entityId, string? details = null);

    Task<PagedResultDto<AuditLogDto>> GetLogsAsync(AuditLogQueryDto query);
}