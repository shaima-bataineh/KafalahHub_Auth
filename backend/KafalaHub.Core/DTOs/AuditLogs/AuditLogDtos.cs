namespace KafalaHub.Core.DTOs.AuditLogs;

public class AuditLogQueryDto
{
    public int? UserId { get; set; }
    public string? Action { get; set; }
    public DateOnly? From { get; set; }
    public DateOnly? To { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}

public record AuditLogDto(
  int Id,
  int UserId,
  string UserName,
  string Action,
  string EntityName,
  int EntityId,
  string? Details,
  DateTime Timestamp);