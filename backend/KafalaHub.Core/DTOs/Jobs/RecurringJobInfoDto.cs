namespace KafalaHub.Core.DTOs.Jobs;

public record RecurringJobInfoDto(
    string Id,
    string Cron,
    DateTime? LastExecution,
    DateTime? NextExecution
);