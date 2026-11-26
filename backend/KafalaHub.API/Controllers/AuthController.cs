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
    public class AuthController(IAuthService auth, IValidator<RegisterRequestDto> registerValidator, IValidator<LoginRequestDto> loginValidator) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request) 
        {
            var result = await registerValidator.ValidateAsync(request);
            if (!result.IsValid)
                return BadRequest(new ValidationProblemDetails(result.ToDictionary()));

            var user = await auth.RegisterAsync(request);
            return StatusCode(StatusCodes.Status201Created, user);

        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var validation = await loginValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(new ValidationProblemDetails(validation.ToDictionary()));

            return Ok(await auth.LoginAsync(request));
        }
        [Authorize]
        [HttpGet("me")]
        public IActionResult Me() =>
            Ok(new { id = User.FindFirstValue(ClaimTypes.NameIdentifier), role = User.FindFirstValue(ClaimTypes.Role) });
    }
}
