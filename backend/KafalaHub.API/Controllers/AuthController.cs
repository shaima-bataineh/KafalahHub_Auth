using FluentValidation;
using KafalaHub.Core.DTOs.Auth;
using KafalaHub.Core.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KafalaHub.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService auth, IValidator<RegisterRequestDto> validator) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDto request) 
        {
            var result = await validator.ValidateAsync(request);
            if (!result.IsValid)
                return BadRequest(new ValidationProblemDetails(result.ToDictionary()));

            var user = await auth.RegisterAsync(request);
            return StatusCode(StatusCodes.Status201Created, user);

        }
    }
}
