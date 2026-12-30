using KafalaHub.Core.Constants;
using KafalaHub.Core.DTOs.AuditLogs;
using KafalaHub.Core.DTOs.Disbursement;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KafalaHub.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AuditLogsController(IAuditService auditService) : ControllerBase
{
    // GET /api/AuditLogs?userId=&action=&from=2026-12-01&to=2026-12-31&pageNumber=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<AuditLogDto>>> GetAll([FromQuery] AuditLogQueryDto query) =>
      Ok(await auditService.GetLogsAsync(query));

    // action names for the admin filter dropdown
    [HttpGet("actions")]
    public ActionResult<string[]> GetActions() => Ok(AuditActions.All);
}