using FluentValidation;
using KafalaHub.Core.DTOs.Auth;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService auth) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request) 
        {
            
            var user = await auth.RegisterAsync(request);
            return StatusCode(StatusCodes.Status201Created, user);

        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {

            return Ok(await auth.LoginAsync(request));
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(RefreshRequestDto request) =>
            Ok(await auth.RefreshAsync(request));

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(RefreshRequestDto request)
        {
            await auth.LogoutAsync(request);
            return NoContent();
        }

    }
}
