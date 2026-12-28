using Hangfire;
using Hangfire.Storage;
using KafalaHub.Core.DTOs.Jobs;
using KafalaHub.Core.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KafalaHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class JobsController(JobStorage jobStorage, IRecurringJobManager recurringJobManager) : ControllerBase
{
    [HttpGet]
    public ActionResult<List<RecurringJobInfoDto>> GetRecurringJobs()
    {
        var jobs = LoadRecurringJobs()
            .OrderBy(j => j.Id)
            .Select(j => new RecurringJobInfoDto(j.Id, j.Cron, j.LastExecution, j.NextExecution))
            .ToList();

        return Ok(jobs);
    }

    // Queues the job to run now; Hangfire runs it in the background.
    [HttpPost("{jobId}/trigger")]
    public IActionResult Trigger(string jobId)
    {
        var exists = LoadRecurringJobs().Any(j => j.Id == jobId);

        if (!exists)
            throw new NotFoundException($"Recurring job '{jobId}' was not found.");

        recurringJobManager.Trigger(jobId);

        return Ok(new
        {
            message = $"Job '{jobId}' was queued and will run in a few seconds."
        });
    }

    private List<RecurringJobDto> LoadRecurringJobs()
    {
        using var connection = jobStorage.GetConnection();

        return connection.GetRecurringJobs();
    }
}