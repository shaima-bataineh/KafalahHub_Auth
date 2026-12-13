using KafalaHub.Core.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KafalaHub.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HangfireAuthController : ControllerBase
{
    [HttpPost("login")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Login()
    {
        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30)
        };

        await HttpContext.SignInAsync(
            "HangfireCookie",
            User,
            authProperties
        );

        return Ok(new
        {
            message = "Hangfire access granted",
            url = "/hangfire"
        });
    }
}