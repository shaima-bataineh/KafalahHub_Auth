using KafalaHub.Core.DTOs;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiAssistantController(IAiAssistantService aiAssistantService) : ControllerBase
    {
        [HttpPost("chat")]
        [AllowAnonymous]
        [EnableRateLimiting("ai-chat")]
        public async Task<ActionResult<ChatResponseDto>> Chat(
        [FromBody] ChatRequestDto request,
        CancellationToken ct)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int? userId = int.TryParse(userIdClaim, out var parsedId) && parsedId > 0
                ? parsedId
                : null;

            var role = User.FindFirstValue(ClaimTypes.Role);

            var response = await aiAssistantService.AskAsync(request, userId, role, ct);
            return Ok(response);
        }
    }
}
